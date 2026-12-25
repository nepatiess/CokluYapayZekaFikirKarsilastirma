using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using CokluYapayZekaFikirKarsilastirma.Models;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public sealed class HistoryRow
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public int ModelCount { get; set; }
        public string AnalysisStatus { get; set; } = string.Empty;
    }

    public sealed class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string? dbPath = null)
        {
            string path = dbPath ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CokluYapayZekaFikirKarsilastirma",
                "history.db");

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            _connectionString = $"Data Source={path}";
        }

        public async Task InitializeAsync()
        {
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            string sql = @"
                CREATE TABLE IF NOT EXISTS Questions (
                    QuestionId INTEGER PRIMARY KEY AUTOINCREMENT,
                    QuestionText TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Responses (
                    ResponseId INTEGER PRIMARY KEY AUTOINCREMENT,
                    QuestionId INTEGER NOT NULL,
                    ModelName TEXT NOT NULL,
                    ResponseText TEXT NOT NULL,
                    Duration REAL NOT NULL,
                    Status TEXT NOT NULL,
                    FOREIGN KEY(QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS Comparisons (
                    ComparisonId INTEGER PRIMARY KEY AUTOINCREMENT,
                    QuestionId INTEGER NOT NULL,
                    Agreement TEXT NOT NULL,
                    Disagreement TEXT NOT NULL,
                    Summary TEXT NOT NULL,
                    FOREIGN KEY(QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE
                );";

            using var cmd = new SqliteCommand(sql, conn);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> SaveQueryAndResponsesAsync(string question, IEnumerable<AIResponse> responses)
        {
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            using var tx = conn.BeginTransaction();

            var insertQ = conn.CreateCommand();
            insertQ.Transaction = tx;
            insertQ.CommandText = @"
                INSERT INTO Questions (QuestionText, CreatedAt) VALUES ($q, $d);
                SELECT last_insert_rowid();";
            insertQ.Parameters.AddWithValue("$q", question);
            insertQ.Parameters.AddWithValue("$d", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            int qId = Convert.ToInt32(await insertQ.ExecuteScalarAsync());

            foreach (var r in responses)
            {
                var insertR = conn.CreateCommand();
                insertR.Transaction = tx;
                insertR.CommandText = @"
                    INSERT INTO Responses (QuestionId, ModelName, ResponseText, Duration, Status)
                    VALUES ($qid, $m, $txt, $dur, $st);";
                insertR.Parameters.AddWithValue("$qid", qId);
                insertR.Parameters.AddWithValue("$m", r.ModelName);
                insertR.Parameters.AddWithValue("$txt", r.ResponseText);
                insertR.Parameters.AddWithValue("$dur", r.ResponseTime);
                insertR.Parameters.AddWithValue("$st", r.IsSuccess ? "OK" : "ERR");
                await insertR.ExecuteNonQueryAsync();
            }

            tx.Commit();
            return qId;
        }

        public async Task SaveComparisonAsync(int questionId, ComparisonResult result)
        {
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Comparisons (QuestionId, Agreement, Disagreement, Summary)
                VALUES ($qid, $a, $d, $s);";
            cmd.Parameters.AddWithValue("$qid", questionId);
            cmd.Parameters.AddWithValue("$a", string.Join(" | ", result.AgreementPoints));
            cmd.Parameters.AddWithValue("$d", string.Join(" | ", result.DisagreementPoints));
            cmd.Parameters.AddWithValue("$s", result.OverallSummary);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<HistoryRow>> GetHistoryAsync(string? search, DateTime? fromDate, string? statusFilter)
        {
            var list = new List<HistoryRow>();
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT
                    q.QuestionId,
                    q.QuestionText,
                    q.CreatedAt,
                    (SELECT COUNT(*) FROM Responses r WHERE r.QuestionId = q.QuestionId) AS ModelCount,
                    CASE WHEN EXISTS (SELECT 1 FROM Comparisons c WHERE c.QuestionId = q.QuestionId)
                         THEN 'Analiz Edildi' ELSE 'Analiz Yok' END AS AnalysisStatus
                FROM Questions q
                WHERE ($search = '' OR q.QuestionText LIKE '%' || $search || '%')
                  AND ($date = '' OR substr(q.CreatedAt, 1, 10) >= $date)
                ORDER BY q.QuestionId DESC;";

            cmd.Parameters.AddWithValue("$search", (search ?? string.Empty).Trim());
            cmd.Parameters.AddWithValue("$date", fromDate.HasValue ? fromDate.Value.ToString("yyyy-MM-dd") : string.Empty);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new HistoryRow
                {
                    QuestionId = reader.GetInt32(0),
                    QuestionText = reader.GetString(1),
                    CreatedAt = reader.GetString(2),
                    ModelCount = reader.GetInt32(3),
                    AnalysisStatus = reader.GetString(4)
                };

                if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Tümü" && row.AnalysisStatus != statusFilter)
                    continue;

                list.Add(row);
            }
            return list;
        }

        public async Task DeleteQueryAsync(int questionId)
        {
            using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Questions WHERE QuestionId = $id;";
            cmd.Parameters.AddWithValue("$id", questionId);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
