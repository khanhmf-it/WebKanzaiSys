var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}");

app.Run();
//TÌM KI?M
//NGU?N D? LI?U
//T?O MÃ
//TÍNH TOÁN S? L??NG
//YÊU C?U BÁO GIÁ
//L?A CH?N NHÀ CUNG C?P
//YÊU C?U HÀNG HÓA
//PHÁT HÀNH - QU?N LÝ PO
//QU?N LÝ KHO
