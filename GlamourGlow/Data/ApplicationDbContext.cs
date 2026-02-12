using GlamourGlow.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GlamourGlow.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category -> Products
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            // User -> Orders
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            // Order -> OrderItems
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            // Product -> OrderItems
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> CartItems
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(ci => ci.UserId);

            // Product -> CartItems
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> WishlistItems
            modelBuilder.Entity<WishlistItem>()
                .HasOne(wi => wi.User)
                .WithMany(u => u.WishlistItems)
                .HasForeignKey(wi => wi.UserId);

            // Product -> WishlistItems
            modelBuilder.Entity<WishlistItem>()
                .HasOne(wi => wi.Product)
                .WithMany(p => p.WishlistItems)
                .HasForeignKey(wi => wi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review -> Product & User
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> Addresses
            modelBuilder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId);

            modelBuilder.Entity<Coupon>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Slug)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique();

            // ── Seed Categories ──
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Lips", Slug = "lips", Icon = "💄" },
                new Category { Id = 2, Name = "Eyes", Slug = "eyes", Icon = "👁️" },
                new Category { Id = 3, Name = "Face", Slug = "face", Icon = "🌸" },
                new Category { Id = 4, Name = "Skincare", Slug = "skincare", Icon = "🧴" },
                new Category { Id = 5, Name = "Tools & Brushes", Slug = "tools-brushes", Icon = "🖌️" },
                new Category { Id = 6, Name = "Sets & Gifts", Slug = "sets-gifts", Icon = "🎁" }
            );

            // ── Seed Products (all 12 from the shop page) ──
            var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, CategoryId = 1, Name = "Velvet Matte Lipstick — Rose Petal", Slug = "velvet-matte-lipstick-rose-petal", Brand = "Glamour Glow", Description = "A luxurious matte lipstick with a velvety finish. Long-lasting formula that keeps your lips hydrated all day.", Price = 24.00m, Shade = "Rose Petal", StockQuantity = 150, Rating = 5.0, ReviewCount = 2847, IsBestseller = true, Emoji = "💄", CreatedAt = now },
                new Product { Id = 2, CategoryId = 2, Name = "Dreamy Eyeshadow Palette — Sunset Dreams", Slug = "dreamy-eyeshadow-palette-sunset-dreams", Brand = "Petal Luxe", Description = "12 stunning shades inspired by golden sunsets. Highly pigmented, blendable, and long-wearing.", Price = 48.00m, StockQuantity = 80, Rating = 5.0, ReviewCount = 1523, IsNew = true, Emoji = "🎨", CreatedAt = now },
                new Product { Id = 3, CategoryId = 3, Name = "Dewy Glow Setting Spray", Slug = "dewy-glow-setting-spray", Brand = "Glow Labs", Description = "Lock in your makeup look with this refreshing dewy setting spray. Gives a natural, lit-from-within glow.", Price = 27.00m, DiscountPrice = 18.90m, StockQuantity = 200, Rating = 4.0, ReviewCount = 987, SalePercentage = 30, Emoji = "✨", CreatedAt = now },
                new Product { Id = 4, CategoryId = 3, Name = "Silk Blush Duo — Cherry Blossom", Slug = "silk-blush-duo-cherry-blossom", Brand = "Rose & Bloom", Description = "A limited edition blush duo with two complementary shades. Silky smooth texture that melts into skin.", Price = 32.00m, Shade = "Cherry Blossom", StockQuantity = 30, Rating = 5.0, ReviewCount = 2104, IsLimited = true, Emoji = "🌹", CreatedAt = now },
                new Product { Id = 5, CategoryId = 3, Name = "Luminous Pressed Powder — Honey Glow", Slug = "luminous-pressed-powder-honey-glow", Brand = "Glamour Glow", Description = "A finely milled pressed powder that sets makeup while adding a luminous glow. Lightweight and buildable.", Price = 28.00m, Shade = "Honey Glow", StockQuantity = 100, Rating = 5.0, ReviewCount = 756, IsNew = true, Emoji = "🪞", CreatedAt = now },
                new Product { Id = 6, CategoryId = 1, Name = "Glossy Lip Oil — Strawberry Kiss", Slug = "glossy-lip-oil-strawberry-kiss", Brand = "Petal Luxe", Description = "A nourishing lip oil with a glossy, non-sticky finish. Infused with strawberry extract and vitamin E.", Price = 21.00m, DiscountPrice = 15.75m, Shade = "Strawberry Kiss", StockQuantity = 120, Rating = 5.0, ReviewCount = 1892, SalePercentage = 25, Emoji = "👄", CreatedAt = now },
                new Product { Id = 7, CategoryId = 2, Name = "Ultra-Fine Brow Pencil — Soft Brown", Slug = "ultra-fine-brow-pencil-soft-brown", Brand = "Bloom Beauty", Description = "An ultra-fine tip brow pencil for precise, hair-like strokes. Waterproof and long-lasting.", Price = 14.00m, Shade = "Soft Brown", StockQuantity = 250, Rating = 5.0, ReviewCount = 3201, IsBestseller = true, Emoji = "🖌️", CreatedAt = now },
                new Product { Id = 8, CategoryId = 4, Name = "Hyaluronic Acid Serum — Glass Skin", Slug = "hyaluronic-acid-serum-glass-skin", Brand = "Glow Labs", Description = "A lightweight serum with hyaluronic acid that deeply hydrates for a glass-skin effect.", Price = 36.00m, StockQuantity = 90, Rating = 5.0, ReviewCount = 1456, IsNew = true, Emoji = "🧴", CreatedAt = now },
                new Product { Id = 9, CategoryId = 5, Name = "Floral Nail Lacquer Set — Garden Party", Slug = "floral-nail-lacquer-set-garden-party", Brand = "Rose & Bloom", Description = "A set of 6 pastel nail polishes inspired by spring gardens. Chip-resistant and quick-drying.", Price = 22.00m, StockQuantity = 60, Rating = 4.0, ReviewCount = 645, Emoji = "💅", CreatedAt = now },
                new Product { Id = 10, CategoryId = 3, Name = "Creamy Concealer — Fair Porcelain", Slug = "creamy-concealer-fair-porcelain", Brand = "Petal Luxe", Description = "Full-coverage creamy concealer that blends seamlessly and lasts all day without creasing.", Price = 22.00m, DiscountPrice = 17.60m, Shade = "Fair Porcelain", StockQuantity = 180, Rating = 5.0, ReviewCount = 2310, SalePercentage = 20, Emoji = "🌺", CreatedAt = now },
                new Product { Id = 11, CategoryId = 6, Name = "Spring Gift Set — Blooming Beauty Box", Slug = "spring-gift-set-blooming-beauty-box", Brand = "Glamour Glow", Description = "A curated gift set featuring our best-selling products in a beautiful spring-themed box.", Price = 65.00m, StockQuantity = 25, Rating = 5.0, ReviewCount = 890, IsLimited = true, Emoji = "🎀", CreatedAt = now },
                new Product { Id = 12, CategoryId = 4, Name = "Overnight Recovery Mask — Beauty Sleep", Slug = "overnight-recovery-mask-beauty-sleep", Brand = "Glow Labs", Description = "A rich overnight mask that repairs and rejuvenates skin while you sleep. Wake up to radiant, refreshed skin.", Price = 34.00m, StockQuantity = 110, Rating = 5.0, ReviewCount = 1678, IsBestseller = true, Emoji = "🌙", CreatedAt = now }
            );

            // ── Seed Coupons ──
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon { Id = 1, Code = "SPRING20", DiscountType = "percentage", DiscountValue = 20m, MinOrderValue = 50m, ExpiresAt = new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc), IsActive = true },
                new Coupon { Id = 2, Code = "GLOW10", DiscountType = "fixed", DiscountValue = 10m, MinOrderValue = 30m, ExpiresAt = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc), IsActive = true }
            );
        }
    }
}
