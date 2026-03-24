#nullable enable
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebBanHang_2380615001.Models;
using WebBanHang_2380615001.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- 1. ĐĂNG KÝ DỊCH VỤ (SERVICES) ---
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1000);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Cấu hình Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
.AddDefaultTokenProviders()
.AddDefaultUI()
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

// --- 2. SEED DATABASE (GIỮ NGUYÊN DANH SÁCH 9 SẢN PHẨM CỦA BẠN) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    if (context.Database.CanConnect())
    {
        context.Products.RemoveRange(context.Products);
        context.Categories.RemoveRange(context.Categories);
        context.SaveChanges();

        var categories = new List<Category>
        {
            new Category { Name = "Khô Gà" },
            new Category { Name = "Khô Bò" },
            new Category { Name = "Bánh Tráng Trộn" }
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();

        var khoGa = categories.First(c => c.Name == "Khô Gà");
        var khoBo = categories.First(c => c.Name == "Khô Bò");
        var banhTrangTron = categories.First(c => c.Name == "Bánh Tráng Trộn");

        var products = new List<Product>
        {
            new Product { Name = "Khô Gà Lá Chanh", Price = 120000, Description = "Khô gà lá chanh thơm ngon, đậm vị.", CategoryId = khoGa.Id, ImageUrl = "https://matrala.vn" },
            new Product { Name = "Khô Gà Xé Cay", Price = 110000, Description = "Khô gà xé cay, cay nồng, hấp dẫn.", CategoryId = khoGa.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Khô Gà Bơ Tỏi", Price = 130000, Description = "Khô gà bơ tỏi thơm lừng, béo ngậy.", CategoryId = khoGa.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Khô Bò Miếng", Price = 250000, Description = "Khô bò miếng dai ngon, đậm đà.", CategoryId = khoBo.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Khô Bò Sợi", Price = 230000, Description = "Khô bò sợi mềm, thấm vị.", CategoryId = khoBo.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Khô Bò Cay", Price = 260000, Description = "Khô bò cay nồng, thách thức vị giác.", CategoryId = khoBo.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Bánh Tráng Trộn Đặc Biệt", Price = 35000, Description = "Bánh tráng trộn đặc biệt, đủ loại topping.", CategoryId = banhTrangTron.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Bánh Tráng Trộn Tôm Khô", Price = 30000, Description = "Bánh tráng trộn tôm khô, đậm đà hương vị.", CategoryId = banhTrangTron.Id, ImageUrl = "https://placeholder.com" },
            new Product { Name = "Bánh Tráng Trộn Trứng Cút", Price = 32000, Description = "Bánh tráng trộn trứng cút béo ngậy.", CategoryId = banhTrangTron.Id, ImageUrl = "https://placeholder.com" }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}

// --- 3. CẤU HÌNH HTTP REQUEST PIPELINE ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession(); // Đặt trước UseRouting theo ảnh mẫu của bạn
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// --- 4. PHẦN BỔ SUNG ĐỂ SỬA LỖI 404 (Cực kỳ quan trọng) ---
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Để chạy được trang Đăng ký/Đăng nhập của Identity

app.Run();
