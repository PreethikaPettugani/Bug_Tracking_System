
using BugTrackingSystem.Data;
using BugTrackingSystem.Services;
using BugTrackingSystem.Services.Interface;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace BugTrackingSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers()
               .AddJsonOptions(options =>
               {
                   options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
               });

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<BugDbContext>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IBugService, BugService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();



            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
