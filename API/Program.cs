using System.Text.Json;
using Application.IRepository;
using Application.IService;
using Application.Service;
using Domain;
using Domain.Household;
using Domain.MasterData;
using Infrastructure.Context;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

try
{
    if (!File.Exists(Constants.ConfigFileName))
    {
        Config config = new()
        {
            SiteName = "My App",
            FrontendBaseUrl = "http://localhost:4200",
            AllowRegistration = true,
            AllowLogin = true,
            Port = 5150,
            AdminEmail = "test@example.com",
            Authority = "",
            ClientId = "",
            ClientSecret = ""
        };

        var json = JsonSerializer.Serialize(
            config,
            new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(Constants.ConfigFileName, json);
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    return;
}

builder.Configuration.AddJsonFile(
    Constants.ConfigFileName,
    optional: false,
    reloadOnChange: true);

builder.Services
    .AddOptions<Config>()
    .Bind(builder.Configuration);

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedEmail = true;
        options.Password.RequiredLength = 12;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ConfigDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.None;
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200", "http://192.168.178.80:4200", "https://192.168.178.80:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders("Access-Control-Allow-Origin", "Access-Control-Allow-Credentials", "Access-Control-Allow-Method")
            .SetPreflightMaxAge(TimeSpan.FromSeconds(3600));
    });
});

var authority = builder.Configuration.GetValue<string>("Authority", "");
var clientId = builder.Configuration.GetValue<string>("ClientId", "");
var clientSecret = builder.Configuration.GetValue<string>("ClientSecret", "");

if (!string.IsNullOrEmpty(authority) && !string.IsNullOrEmpty(clientId) && !string.IsNullOrEmpty(clientSecret))
{
    builder.Services
        .AddAuthentication()
        .AddOpenIdConnect("oidc", options =>
        {
            options.SignInScheme = IdentityConstants.ExternalScheme;
            options.Authority = authority;
            options.ClientId = clientId;
            options.ClientSecret = clientSecret;

            options.CallbackPath = "/signin-oidc";
            options.ResponseType = "code";
            options.Scope.Add("profile");
            options.Scope.Add("email");
            options.GetClaimsFromUserInfoEndpoint = true;
        });
}

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

Environment.SetEnvironmentVariable("AppendManifestToken_SQLiteProviderManifest",";BinaryGUID=True;");

builder.Services.AddDbContext<ConfigDbContext>(options =>
    options.UseSqlite(
        "Data Source=" + Path.Combine(Constants.SqLiteDbName) + ";", 
        x => x.MigrationsAssembly("Migrations"))
);

builder.Logging.AddConsole();

// Add Repositories
builder.Services.AddScoped<IHouseholdRepository, HouseholdRepository>();
builder.Services.AddScoped<IGroceryListRepository, GroceryListRepository>();
builder.Services.AddScoped<IGroceryRepository, GroceryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IMeasurementRepository, MeasurementRepository>();
builder.Services.AddScoped<IStoreRepository, StoreRepository>();

// Add Services
builder.Services.AddScoped<IHouseholdService, HouseholdService>();
builder.Services.AddScoped<IGroceryListService, GroceryListService>();
builder.Services.AddScoped<IGroceryService, GroceryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IMeasurementService, MeasurementService>();
builder.Services.AddScoped<IStoreService, StoreService>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddTransient<IMailService, MailService>();
builder.Services.AddTransient<IEmailSender<ApplicationUser>,IdentityEmailSender>();

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromSeconds(10);
});

var port = builder.Configuration.GetValue<int>("Port", 5041);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ConfigDbContext>();
    context.Database.Migrate();
    
    Console.WriteLine("Configuration database ready!");
}

try
{
    CreateAdminRole(app.Services.CreateScope());
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run("https://0.0.0.0:" + port);


async void CreateAdminRole(IServiceScope scope)
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    const string adminRole = "Admin";

    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        var createRole = await roleManager.CreateAsync(
            new IdentityRole(adminRole));

        if (!createRole.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", createRole.Errors.Select(e => e.Description)));
        }
    }

    // Configure this value yourself, e.g. via an environment variable.
    var adminEmail = builder.Configuration.GetValue<string>("AdminMail", "test@example.com");

    if (string.IsNullOrWhiteSpace(adminEmail)) return;
    
    var user = await userManager.FindByEmailAsync(adminEmail);

    // Promote only an existing, confirmed account.
    if (user is null || !user.EmailConfirmed ||
        await userManager.IsInRoleAsync(user, adminRole)) return;
    
    var addToRole = await userManager.AddToRoleAsync(user, adminRole);

    if (!addToRole.Succeeded)
    {
        throw new InvalidOperationException(
            string.Join("; ", addToRole.Errors.Select(e => e.Description)));
    }
    else
    {
        var userService = services.GetRequiredService<IUserService>();
        userService?.InvalidateSession(user.Id);
    }
}