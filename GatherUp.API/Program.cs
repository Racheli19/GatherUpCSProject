using GatherUp.API.Middleware;
using GatherUp.BL.services;
using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using GatherUp.Infrastructure;
using GatherUp.Infrastructure.Email;
using GatherUp.Infrastructure.XML;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace GatherUp.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var xmlPath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, builder.Configuration["XmlPath"]!));
            Directory.CreateDirectory(xmlPath);

            builder.Services.AddSingleton<IRepository<Event>>(_ => new XmlRepository<Event>(xmlPath));
            builder.Services.AddSingleton<IRepository<Participant>>(_ => new XmlRepository<Participant>(xmlPath));
            builder.Services.AddSingleton<IRepository<EventManager>>(_ => new XmlRepository<EventManager>(xmlPath));
            builder.Services.AddSingleton<IRepository<EventHost>>(_ => new XmlRepository<EventHost>(xmlPath));
            builder.Services.AddSingleton<IRepository<VendorAllocation>>(_ => new XmlRepository<VendorAllocation>(xmlPath));
            builder.Services.AddSingleton<IRepository<Poll>>(_ => new XmlRepository<Poll>(xmlPath));
            builder.Services.AddSingleton<IRepository<ReceiptDetails>>(_ => new ReceiptXmlRepository(xmlPath));

            builder.Services.AddSingleton<IEventNotifier, EventNotifier>();
            builder.Services.AddSingleton<IEmailService>(_ => 
                new EmailService(
                    builder.Configuration["Email:SenderEmail"]!,
                    builder.Configuration["Email:AppPassword"]!));

            builder.Services.AddSingleton<EventManagerService>();
            builder.Services.AddSingleton<ParticipantManager>();
            builder.Services.AddSingleton<FinanceManager>();
            builder.Services.AddSingleton<PollManager>();
            builder.Services.AddSingleton<VendorManager>();
            builder.Services.AddSingleton<EventNotificationService>();

            var jwtKey = builder.Configuration["Jwt:Key"]!;
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                    };
                });

            builder.Services.AddAuthorization();
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddCors(options => options.AddDefaultPolicy(p =>
                p.WithOrigins("http://localhost:5189", "https://localhost:7252").AllowAnyMethod().AllowAnyHeader()));

            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            var app = builder.Build();

            // אתחול EventNotificationService כדי שיתחיל להאזין לאירועים
            app.Services.GetRequiredService<EventNotificationService>();

            // --- Pipeline ---
            // 1. Middleware גלובלי לניהול שגיאות
            app.UseMiddleware<ExceptionMiddleware>();

            app.UseStaticFiles();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors();

            // 3. Authentication לפני Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
