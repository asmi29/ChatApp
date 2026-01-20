using AdminMicroservice.Models;
using AdminMicroservice.Repository;
using Microsoft.EntityFrameworkCore;
namespace AdminMicroservice
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AdminDbContext>(i=>i.UseSqlServer
            (builder.Configuration.GetConnectionString("AdminDbConnectionString")));
                
            builder.Services.AddTransient<AdminDbContext>();
            builder.Services.AddTransient<AdminRepository>(i => new AdminRepository(i.GetRequiredService<AdminDbContext>()));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

            }

            app.UseHttpsRedirection();
            app.UseCors(o => o.WithOrigins("*").AllowAnyHeader().AllowAnyMethod());
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
