using StokTakipProjesi.Models;

namespace StokTakipProjesi.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Eğer zaten veri varsa, ekleme
            if (context.Urunler.Any())
            {
                return;
            }

            var urunler = new Urun[]
            {
                new Urun { Ad = "Laptop", Stok = 10, Fiyat = 15000.00m },
                new Urun { Ad = "Mouse", Stok = 50, Fiyat = 150.00m },
                new Urun { Ad = "Klavye", Stok = 25, Fiyat = 300.00m },
                new Urun { Ad = "Monitör", Stok = 15, Fiyat = 2500.00m },
                new Urun { Ad = "Kulaklık", Stok = 30, Fiyat = 200.00m }
            };

            context.Urunler.AddRange(urunler);
            context.SaveChanges();
        }
    }
}
