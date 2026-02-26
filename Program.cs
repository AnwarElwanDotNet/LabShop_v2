using LapShop;
using LapShop.BL;
using LapShop.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);


#region CORS
builder.Services.AddCors(options =>
{
options.AddDefaultPolicy(policy =>
{
policy.AllowAnyOrigin()
      .AllowAnyMethod()
      .AllowAnyHeader();
});
});

#endregion

#region Services
builder.Services.AddControllersWithViews();
//builder.Services.AddControllers();
#endregion

#region DbContext
builder.Services.AddDbContext<LapShopDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Entity FrameWork
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
options.Password.RequiredLength = 8;
options.Password.RequireNonAlphanumeric = true;
options.Password.RequireUppercase = true;
options.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<LapShopDbContext>(); 
#endregion

#region Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
options.AccessDeniedPath = "/Users/AccessDenied";
options.Cookie.Name = "Cookie";
options.Cookie.HttpOnly = true;
options.ExpireTimeSpan = TimeSpan.FromMinutes(720);
options.LoginPath = "/Users/Login";
options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
options.SlidingExpiration = true;
}); 
#endregion


#region Dependency Injection
builder.Services.AddScoped<ICategories, ClsCategories>();
builder.Services.AddScoped<IItems, ClsItems>();
builder.Services.AddScoped<IItemsType, ClsItemsType>();
builder.Services.AddScoped<IOS, ClsOs>();
builder.Services.AddScoped<ISettings, ClsSettings>();
builder.Services.AddScoped<IItemImages, ClsItemImage>();
builder.Services.AddScoped<IRolePermission, ClsRolesPermission>();
builder.Services.AddScoped<ISalesInvoice, ClsSalesInvoice>();
builder.Services.AddScoped<ISalesInvoiceItems, ClsSalesInvoiceItems>();
builder.Services.AddScoped<ISlider, ClsSlider>();
builder.Services.AddScoped<IPages, ClsPages>();
#endregion

#region Session And Coockies
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
#endregion



#region Swager
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Lap Shop Api",
        Description = "Lap Shop Api access Data in Data Base With Apis Controllers",
        TermsOfService = new Uri("https://itlegend.net/ar/learn-path/course-player/3447ff38-1809-4495-bfbd-6a3da119ca0a"),
        Contact = new OpenApiContact
        {
            Email = "anwarelwan6@gmail.com",
            Name = "Anwar Elwan",
            Url = new Uri("https://itlegend.net/ar/learn-path/course-player/3447ff38-1809-4495-bfbd-6a3da119ca0a"),
        },
        License = new OpenApiLicense
        {
            Name = "It Legend",
            Url = new Uri("https://itlegend.net/ar/learn-path/course-player/3447ff38-1809-4495-bfbd-6a3da119ca0a"),
        }
    });

    var xmlComments = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var fullPath = Path.Combine(AppContext.BaseDirectory, xmlComments);

    if (File.Exists(fullPath))
        option.IncludeXmlComments(fullPath);
});

#endregion




//Swager End



var app = builder.Build();


app.UseCors();


// ======= Middleware =======
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI(option =>
{
    option.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    option.RoutePrefix = "swagger";
});




app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();







#region ======= Routing =======
app.MapControllerRoute(
name: "default",
pattern: "{controller=Home}/{action=Index}/{id?}"
);


app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

#endregion

app.MapControllers();

app.Run();

