
using Microsoft.EntityFrameworkCore;
using WebApiDemo.Data;

namespace WebApiDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<SchoolDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection")));

            // Default logging configuration
            builder.Logging.ClearProviders();      // Optional: clear default providers
            builder.Logging.AddConsole();          // Add console logging
            builder.Logging.AddDebug();            // Add debug logging

            // Optional: Add file logging (with third-party provider like Serilog)
            //By default, ASP.NET Core logs to Console in development.

           // builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
