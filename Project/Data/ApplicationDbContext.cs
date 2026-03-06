using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Projectmunka.Models;
using static System.Net.Mime.MediaTypeNames;

namespace Projectmunka.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Kategóriák feltöltése (Seed)
            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Tejtermékek" },
                new Category { CategoryId = 2, Name = "Húsáruk" },
                new Category { CategoryId = 3, Name = "Pékáruk" },
                new Category { CategoryId = 4, Name = "Tisztálkodásiszer" },
                new Category { CategoryId = 5, Name = "Vegyeskereskedés" }, // (Elemek, lakat, cérna stb.)
                new Category { CategoryId = 6, Name = "Alkohol" },
                new Category { CategoryId = 7, Name = "Üdítő és Ital" },
                new Category { CategoryId = 8, Name = "Édesség és Rágcsálnivaló" },
                new Category { CategoryId = 9, Name = "Konzerv és Alapanyag" }
            );

            // 2. Termékek feltöltése (Seed)
            builder.Entity<Product>().HasData(
     // --- TISZTÁLKODÁS ÉS KOZMETIKA (CategoryId = 4) ---
     new Product
     {
         ProductId = 10,
         Name = "Kallos Sampon 1L",
         Type = "Sampon",
         Price = 1550m,
         Weight = 1.0,
         CategoryId = 4,
         ImageUrl = "/images/kallos.jpg"
     },
    new Product
    {
        ProductId = 11,
        Name = "Taft Hajlakk 250ml",
        Type = "Hajápolás",
        Price = 1680m,
        Weight = 0.25,
        CategoryId = 4,
        ImageUrl = "/images/taft_strong.jpg"
    },
    new Product
    {
        ProductId = 12,
        Name = "Nivea Deo Men 150ml",
        Type = "Dezodor",
        Price = 1269m,
        Weight = 0.15,
        CategoryId = 4,
        ImageUrl = "/images/nivea_man.jpg"
    },
    new Product
    {
        ProductId = 13,
        Name = "Baba Sampon 400ml",
        Type = "Sampon",
        Price = 1350m,
        Weight = 0.4,
        CategoryId = 4,
        ImageUrl = "/images/baba_tusf.jpg"
    },
    new Product
    {
        ProductId = 14,
        Name = "Wu2 Sampon 1L",
        Type = "Sampon",
        Price = 1499m,
        Weight = 1.0,
        CategoryId = 4,
        ImageUrl = "/images/Wu2.jpg"
    },
    new Product
    {
        ProductId = 15,
        Name = "Signal Fogkrém 75ml",
        Type = "Szájápolás",
        Price = 599m,
        Weight = 0.075,
        CategoryId = 4,
        ImageUrl = "/images/signal75.jpg"
    },
    new Product
    {
        ProductId = 16,
        Name = "Schauma Sampon 480ml",
        Type = "Sampon",
        Price = 1399m,
        Weight = 0.48,
        CategoryId = 4,
        ImageUrl = "/images/Schauma480ml.jpg"
    },
    new Product
    {
        ProductId = 17,
        Name = "Old Spice Whitewater 150ml",
        Type = "Dezodor",
        Price = 1485m,
        Weight = 0.15,
        CategoryId = 4,
        ImageUrl = "/images/OldSpiceWhiteWater150.jpg"
    },
    new Product
    {
        ProductId = 18,
        Name = "Axe Deo 150ml",
        Type = "Dezodor",
        Price = 1399m,
        Weight = 0.15,
        CategoryId = 4,
        ImageUrl = "/images/AxeDeo150ml.jpg"
    },
    new Product
    {
        ProductId = 19,
        Name = "Fa Deo 150ml",
        Type = "Dezodor",
        Price = 520m,
        Weight = 0.15,
        CategoryId = 4,
        ImageUrl = ""
    },
    new Product
    {
        ProductId = 20,
        Name = "Baba Krémtusfürdő 400ml",
        Type = "Tusfürdő",
        Price = 975m,
        Weight = 0.4,
        CategoryId = 4,
        ImageUrl = "/images/BabaKrémtusf400ml.jpg"
    },
    new Product
    {
        ProductId = 21,
        Name = "Dove Tusfürdő 450ml",
        Type = "Tusfürdő",
        Price = 1490m,
        Weight = 0.45,
        CategoryId = 4,
        ImageUrl = "/images/DoveTusf450mlű.jpg"
    },
    new Product
    {
        ProductId = 22,
        Name = "Dove Folyékony Szappan 500ml",
        Type = "Szappan",
        Price = 1050m,
        Weight = 0.5,
        CategoryId = 4,
        ImageUrl = "/images/DoveFolyekon500ml.jpg"
    },
    new Product
    {
        ProductId = 23,
        Name = "Baba Szappan 90g",
        Type = "Szappan",
        Price = 389m,
        Weight = 0.09,
        CategoryId = 4,
        ImageUrl = "/images/BabaSzappan90.jpg"
    },
    new Product
    {
        ProductId = 24,
        Name = "Gillette Blue 3 Borotva 3db",
        Type = "Borotva",
        Price = 1299m,
        Weight = 0.1,
        CategoryId = 4,
        ImageUrl = "/images/GilletteBlue3.jpg"
    },
    new Product
    {
        ProductId = 25,
        Name = "Gillette Borotvahab 250ml",
        Type = "Borotválkozás",
        Price = 1150m,
        Weight = 0.25,
        CategoryId = 4,
        ImageUrl = "/images/GilletteBorotvahab250ml.jpg"
    },
    new Product
    {
        ProductId = 26,
        Name = "Aquella Nedves Törlőkendő 72db",
        Type = "Higiénia",
        Price = 450m,
        Weight = 0.3,
        CategoryId = 4,
        ImageUrl = "/images/AquellaTorl.jpg"
    },

    // --- ALKOHOL (CategoryId = 6) ---
    new Product
    {
        ProductId = 50,
        Name = "Borsodi Sör 0.5L",
        Type = "Sör",
        Price = 389m,
        Weight = 0.5,
        CategoryId = 6,
        ImageUrl = "/images/BorsodiSor.jpg"
    },
    new Product
    {
        ProductId = 51,
        Name = "Unicum 0.2L",
        Type = "Gyomorkeserű",
        Price = 2890m,
        Weight = 0.2,
        CategoryId = 6,
        ImageUrl = "/images/Unicum0.2L.jpg"
    },
    new Product
    {
        ProductId = 52,
        Name = "Arany Ászok 0.5L",
        Type = "Sör",
        Price = 399m,
        Weight = 0.5,
        CategoryId = 6,
        ImageUrl = "/images/AranyAszok0,5.jpg"
    },
    new Product
    {
        ProductId = 53,
        Name = "Heineken Sör 0.5L",
        Type = "Sör",
        Price = 469m,
        Weight = 0.5,
        CategoryId = 6,
        ImageUrl = "/images/HeinekenSor0,5.jpg"
    },
    new Product
    {
        ProductId = 54,
        Name = "Törley Classic Pezsgő 750ml",
        Type = "Pezsgő",
        Price = 1800m,
        Weight = 0.75,
        CategoryId = 6,
        ImageUrl = "/images/TorleyClassic750.jpg"
    },
    new Product
    {
        ProductId = 55,
        Name = "Royal Vodka 0.2L",
        Type = "Vodka",
        Price = 1499m,
        Weight = 0.2,
        CategoryId = 6,
        ImageUrl = "/images/RoyalVodka0,2.jpg"
    },
    new Product
    {
        ProductId = 56,
        Name = "Somersby Apple 0.33L",
        Type = "Cider",
        Price = 499m,
        Weight = 0.33,
        CategoryId = 6,
        ImageUrl = "/images/SomersbyApple0,33.jpg"
    },

    // --- ÜDÍTŐ ÉS ENERGIAITAL (CategoryId = 7) ---
    new Product
    {
        ProductId = 70,
        Name = "Coca Cola 1.75L",
        Type = "Üdítő",
        Price = 689m,
        Weight = 1.75,
        CategoryId = 7,
        ImageUrl = "/images/CocaCola75.jpg"
    },
    new Product
    {
        ProductId = 71,
        Name = "Hell Classic 250ml",
        Type = "Energiaital",
        Price = 299m,
        Weight = 0.25,
        CategoryId = 7,
        ImageUrl = "/images/HellClassic.jpg"
    },
    new Product
    {
        ProductId = 72,
        Name = "Burn Energy 250ml",
        Type = "Energiaital",
        Price = 345m,
        Weight = 0.25,
        CategoryId = 7,
        ImageUrl = "/images/BurnEnergy.jpg"
    },
    new Product
    {
        ProductId = 73,
        Name = "Monster 500ml",
        Type = "Energiaital",
        Price = 589m,
        Weight = 0.5,
        CategoryId = 7,
        ImageUrl = "/images/MonsterClassic.jpg"
    },
    new Product
    {
        ProductId = 74,
        Name = "Top-Joy 250ml",
        Type = "Üdítő",
        Price = 299m,
        Weight = 0.25,
        CategoryId = 7,
        ImageUrl = "/images/TopJoy250.jpg"
    },
    new Product
    {
        ProductId = 75,
        Name = "Mizse Ásványvíz 1.5L",
        Type = "Ásványvíz",
        Price = 159m,
        Weight = 1.5,
        CategoryId = 7,
        ImageUrl = "MizseAsvanyViz.jpg"
    },
    new Product
    {
        ProductId = 76,
        Name = "Pepsi Cola 2L",
        Type = "Üdítő",
        Price = 679m,
        Weight = 2.0,
        CategoryId = 7,
        ImageUrl = "/images/PepsiCola2L.jpg"
    },

    // --- ÉDESSÉG ÉS RÁGCSÁLNIVALÓ (CategoryId = 8) ---
    new Product
    {
        ProductId = 91,
        Name = "Nógrádi Sós Ropi",
        Type = "Rágcsálnivaló",
        Price = 189m,
        Weight = 0.045,
        CategoryId = 8,
        ImageUrl = "/images/NogradiSosRopi.jpg"
    },
    new Product
    {
        ProductId = 92,
        Name = "Lays Chips Sós",
        Type = "Chips",
        Price = 489m,
        Weight = 0.06,
        CategoryId = 8,
        ImageUrl = "/images/LaysChipsSos.jpg"
    },
    new Product
    {
        ProductId = 93,
        Name = "Knoppers",
        Type = "Ostya",
        Price = 189m,
        Weight = 0.025,
        CategoryId = 8,
        ImageUrl = "/images/Knoppers.jpg"
    },

    // --- KONZERV ÉS ALAPANYAG (CategoryId = 9) ---
    new Product
    {
        ProductId = 110,
        Name = "Univer Mustár 1kg",
        Type = "Alapanyag",
        Price = 1599m,
        Weight = 1.0,
        CategoryId = 9,
        ImageUrl = "/images/UniverMustar1kg.jpg"
    },
    new Product
    {
        ProductId = 111,
        Name = "Globus Sertés Májkrém",
        Type = "Konzerv",
        Price = 190m,
        Weight = 0.062,
        CategoryId = 9,
        ImageUrl = "/images/GlobusSertesMajkrem.jpg"
    },
    new Product
    {
        ProductId = 112,
        Name = "Bens Original Szósz",
        Type = "Mártás",
        Price = 1465m,
        Weight = 0.4,
        CategoryId = 9,
        ImageUrl = "/images/BensOriginalSzosz.jpg"
    }
);
            // Ár oszlop típusának kényszerítése az adatbázisban
            builder.Entity<Product>(entity =>
            {
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            });
        }
    }
}