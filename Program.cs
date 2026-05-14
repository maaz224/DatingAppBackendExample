using System.Text.Json.Serialization;
using DatingBackend.Data;
using DatingBackend.Models;
using DatingBackend.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DatingBackend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //registering the inmemory service
            builder.Services.AddDbContext<AppDbContext>(
                options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // ADD IDENTITY HERE - RIGHT AFTER DBCONTEXT
            builder.Services.AddIdentity<AppUser, IdentityRole<int>>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyCors",  builder => {
                    builder.WithOrigins("http://localhost:3000").AllowAnyMethod().AllowAnyOrigin();
                });
            });
            builder.Services.AddScoped<IUsersRepository, UsersRepository>();
            builder.Services.AddScoped<IMatchRepository, MatchRepository>();
            builder.Services.AddScoped<IMessageRepository, MessagesRepository>();
            builder.Services.AddScoped<DatingBackend.Helpers.AuthService>();
            builder.Services.AddControllers()
              .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
         options.JsonSerializerOptions.WriteIndented = true;
     });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(
                    c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
                        c.RoutePrefix = string.Empty;
                    });

            }
            else
            {
                app.UseHttpsRedirection(); 
            }

                app.UseCors("MyCors");
            // ADD THESE TWO LINES - RIGHT BEFORE MapControllers()
            app.UseAuthentication();  // Add this line
            app.UseAuthorization();
            app.MapControllers();
           

            //app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
