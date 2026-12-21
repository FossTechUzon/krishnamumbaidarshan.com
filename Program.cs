using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FossTech.Data;
using FossTech.Models;
using FossTech.Helpers;
using FossTech.Services;
using FossTech.Props;
using FossTech.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Newtonsoft.Json;
using AspNetCore.SEOHelper;
using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http;
using FossTech.Middlewares;
using FossTech;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Authentication.Google;
using FossTech.Configurations;


var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
           .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();
//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
})
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "IndiaTour";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
    options.SlidingExpiration = true;
});

builder.Services.AddSession(options =>
{
    options.Cookie.IsEssential = true;
    options.Cookie.HttpOnly = true;
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.IOTimeout = TimeSpan.FromMinutes(60);
});



// Add services to the container.

builder.Services.AddControllersWithViews().
    AddNewtonsoftJson(x =>
    {
        x.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    });




var mvcBuilder = builder.Services.AddRazorPages();

#if DEBUG
mvcBuilder.AddRazorRuntimeCompilation();
#endif

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IEmailConfiguration>(builder.Configuration.GetSection("EmailConfiguration").Get<EmailConfiguration>());
builder.Services.AddSingleton<IPhonePeConfiguration>(builder.Configuration.GetSection("PhonePeConfiguration").Get<PhonePeConfiguration>() ?? new PhonePeConfiguration());
builder.Services.AddSingleton<IRazorPayConfiguration>(builder.Configuration.GetSection("RazorPayConfiguration").Get<RazorPayConfiguration>() ?? new RazorPayConfiguration());
builder.Services.AddSingleton<IPaytmConfiguration, DynamicPaytmConfiguration>();
builder.Services.AddHttpClient(); 
builder.Services.AddHttpClient<PhonePeService>();
builder.Services.AddHttpClient<PaytmService>();
builder.Services.AddHttpClient<RazorpayService>();
builder.Services.AddScoped<PhonePeService>();
builder.Services.AddScoped<PaytmService>();
builder.Services.AddScoped<RazorpayService>();
builder.Services.ConfigureWritable<WebsiteSettings>(builder.Configuration.GetSection("WebsiteSettings"));



builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = new PathString("/Account/Login/");

});


builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<ITemplateHelper, TemplateHelper>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseDeveloperExceptionPage();

}
else
{
    app.UseMigrationsEndPoint();
    app.UseDeveloperExceptionPage(); // Enable developer exception page in development mode

    //app.UseExceptionHandler("/Home/Error");
    //app.UseHsts();
}

SeedData.InitializeAsync(app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope().ServiceProvider);

// Ensure Experience column exists in Teams table
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Teams' AND COLUMN_NAME = 'Experience')
            BEGIN
                ALTER TABLE Teams ADD Experience NVARCHAR(MAX) NULL
            END
        ");
    }
    catch { /* Column might already exist or table not yet created */ }
}

// Ensure all Video columns exist (VideoFile, Description, IsActive, SortOrder)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Videos' AND COLUMN_NAME = 'VideoFile')
            BEGIN
                ALTER TABLE Videos ADD VideoFile NVARCHAR(MAX) NULL
            END
        ");
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Videos' AND COLUMN_NAME = 'Description')
            BEGIN
                ALTER TABLE Videos ADD Description NVARCHAR(MAX) NULL
            END
        ");
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Videos' AND COLUMN_NAME = 'IsActive')
            BEGIN
                ALTER TABLE Videos ADD IsActive BIT NOT NULL DEFAULT(1)
            END
        ");
        db.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Videos' AND COLUMN_NAME = 'SortOrder')
            BEGIN
                ALTER TABLE Videos ADD SortOrder INT NOT NULL DEFAULT(0)
            END
        ");
    }
    catch { /* Columns might already exist */ }
}





app.UseHttpsRedirection();


// Configure the view engine to search for views in the theme folder.

app.UseStaticFiles(new StaticFileOptions()
{
    HttpsCompression = Microsoft.AspNetCore.Http.Features.HttpsCompressionMode.Compress,
    OnPrepareResponse = (context) =>
    {
        var headers = context.Context.Response.GetTypedHeaders();
        headers.CacheControl = new Microsoft.Net.Http.Headers.CacheControlHeaderValue
        {
            Public = true,
            MaxAge = TimeSpan.FromDays(30)
        };

    }
});

app.UseXMLSitemap(app.Environment.ContentRootPath);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
//if (!app.Environment.IsDevelopment())
//{
//    app.UseMiddleware(typeof(VisitorCounterMiddleware));

//}

app.UseMiddleware(typeof(VisitorCounterMiddleware));


app.UseSession();

app.MapControllerRoute(
    name: "FossTech",
    "{area:exists}/{controller=FossTech}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();