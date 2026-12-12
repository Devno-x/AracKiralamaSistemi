using AracKiralamaSistemi.Data;
using AracKiralamaSistemi.Forms;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
            DbSeeder.Seed(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Veritabanı hazırlanamadı.\n\n" +
                "SQL Server'ın (SQLEXPRESS) çalıştığını kontrol edin. " +
                "Bağlantı bilgisi Data/Baglanti.cs dosyasındadır.\n\n" +
                ex.Message,
                "Bağlantı Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}
