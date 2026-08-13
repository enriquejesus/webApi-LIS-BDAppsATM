using ATM_WebApi_Intranet.BD_241.Context;
using ATM_WebApi_Intranet.BD_LIS.Context;
using ATM_WebApi_Intranet.Models;
using ATM_WebApi_Intranet.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.RateLimiting;


public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // =============================
        // ✅ DbContext
        // =============================
        builder.Services.AddDbContext<Bd241Contex>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Bd241Connection")));

        builder.Services.AddDbContext<BdLisContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("BdLisConnection")));

        builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

        // =============================
        // ✅ Controllers
        // =============================
        builder.Services.AddControllers();

        // =============================
        // ✅ Swagger (FIX PRINCIPAL)
        // =============================
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // =============================
        // ✅ Rate Limiter
        // =============================
        builder.Services.AddRateLimiter(options =>
        {
            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString();
                }

                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsync(
                    "Demasiadas peticiones. Espere unos segundos.",
                    cancellationToken
                );
            };

            options.AddFixedWindowLimiter("Limit30Por15Seg", opt =>
            {
                opt.PermitLimit = 30;
                opt.Window = TimeSpan.FromSeconds(15);
                opt.QueueLimit = 0;
            });
        });

        // =============================
        // ✅ CORS
        // =============================
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("SecureCors", policy =>
            {
                policy.WithOrigins(
                        "https://api.atm.com.mx",
                        "http://192.168.1.241",
                        "https://189.240.197.46:443"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IEmailService, EmailService>();

        var jwtSettings = builder.Configuration.GetSection("Jwt");
        var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = true; // En producción, solo HTTPS
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        var app = builder.Build();

        // =============================
        // ✅ Pipeline
        // =============================

        if (app.Environment.IsDevelopment())
        {
            // ✅ Swagger activo
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors("SecureCors");

        app.UseRateLimiter();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}