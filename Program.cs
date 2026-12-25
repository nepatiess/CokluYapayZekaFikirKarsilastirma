namespace CokluYapayZekaFikirKarsilastirma
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (ApiAyarlariForm apiForm = new ApiAyarlariForm())
            {
                if (apiForm.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new AnaEkranForm());
        }
    }
}