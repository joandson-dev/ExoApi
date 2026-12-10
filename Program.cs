
using Chapter.webApi.Contexts;
using Chapter.webApi.Repositories;
using Microsoft.EntityFrameworkCore;
using Chapter.webApi.Services.Autenticacao;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configurar conexão com SQL Server
builder.Services.AddDbContext<ChapterContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Registrar serviços
builder.Services.AddControllers();
builder.Services.AddScoped<LivroRepository>();
builder.Services.AddScoped<ProjetoRepository>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<LoginService>();

var chaveJwt = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(chaveJwt))
{
    throw new InvalidOperationException("A chave JWT não foi configurada.");
}

// Configurar autenticação JWT
chaveJwt = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(chaveJwt))
{
    throw new InvalidOperationException("A chave JWT não foi configurada.");
}
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = "ExoApi",
            ValidAudience = "ExoApi",

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(chaveJwt)
            ),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Habilitar Swagger no ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
