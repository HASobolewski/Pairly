using System.Text;
using API.Data;
using API.Interfaces;
using API.Middlewares;
using API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
string tokenKey = builder.Configuration["TokenKey"] ?? throw new Exception("The token key cannot be retrieved");

builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddDbContext<AppDbContext>(option => option.UseSqlite(connectionString));
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(option => option.TokenValidationParameters = new TokenValidationParameters() { IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)), ValidateAudience = false, ValidateIssuer = false, ValidateIssuerSigningKey = true });

WebApplication app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(option => option.AllowAnyHeader().AllowAnyMethod().WithOrigins("https://localhost:4200", "http://localhost:4200"));
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using IServiceScope scope = app.Services.CreateScope();
IServiceProvider services = scope.ServiceProvider;
AppDbContext context = services.GetRequiredService<AppDbContext>();
await context.Database.MigrateAsync();
await Seed.SeedUsers(context);

app.Run();