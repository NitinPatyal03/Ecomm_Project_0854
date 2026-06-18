using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("conn") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
    options.LogoutPath = $"/Identity/Account/Logout";
});
builder.Services.AddAuthentication().AddFacebook(options => { //login with facebook
    options.AppId = "ADD_YOUR_FACEBOOK_APP_ID";
    options.AppSecret = "ADD_YOUR_FACEBOOK_APP_SECRET";
    });
builder.Services.AddAuthentication().AddGoogle(options => {    //login with google
    options.ClientId = "ADD_YOUR_GOOGLE_CLIENT_ID";
    options.ClientSecret = "ADD_YOUR_GOOGLE_CLIENT_SECRET";
});
builder.Services.AddAuthentication() //login with microsoft
    .AddMicrosoftAccount(options =>
    {
        options.ClientId = "ADD_YOUR_MICROSOFT_CLIENT_ID";
        options.ClientSecret = "ADD_YOUR_MICROSOFT_CLIENT_SECRET";
    });
builder.Services.AddAuthentication()  //login with linkden
    .AddLinkedIn(options =>
    {
        options.ClientId = "ADD_YOUR_LINKEDIN_CLIENT_ID";
        options.ClientSecret = "ADD_YOUR_LINKEDIN_CLIENT_SECRET";
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.Configure<StripeSettings>
    (builder.Configuration.GetSection("StripeSetting"));

builder.Services.Configure<EmailSettings>
    (builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<SmsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();

StripeConfiguration.ApiKey = builder.Configuration
    .GetSection("StripeSetting")["Secretkey"];
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
