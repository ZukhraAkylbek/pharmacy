using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NSwag;
using NSwag.Generation.Processors.Security;
using System.Text;
using PharmacyApp.Data;


var builder = WebApplication.CreateBuilder(args);

// Настройка EmailSender (если используешь)
builder.Services.AddTransient<IEmailSender<IdentityUser>, EmailSender>();

// JWT секретный ключ
var jwtSecretKey = builder.Configuration["JwtSettings:Secret"] ?? "Fs84skp2XaLz!r9TnH8QwR5Zx#LpJ3DfGmU7KvN1C@hYe0WdVtBoQXz$MiAsEnLr\r\n";

// Добавление аутентификации и JWT Bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
        ClockSkew = TimeSpan.Zero
    };
});



// Подключение базы данных
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Подключение Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Razor Pages и контроллеры
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// Swagger с поддержкой JWT
builder.Services.AddOpenApiDocument(options =>
{
    options.AddSecurity("Bearer", new NSwag.OpenApiSecurityScheme
    {
        Description = "Введите токен в формате: Bearer {токен}",
        Type = OpenApiSecuritySchemeType.Http,
        In = OpenApiSecurityApiKeyLocation.Header,
        Name = "Authorization",
        Scheme = "Bearer"
    });
    options.OperationProcessors.Add(new AspNetCoreOperationSecurityScopeProcessor("Bearer"));
});



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Создание приложения
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Подключение Identity API (если используешь)
app.MapIdentityApi<IdentityUser>();

app.UseHttpsRedirection();

// Middleware аутентификации и авторизации
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();  // Identity UI

app.Run();

