
using Microsoft.EntityFrameworkCore;
using UserMicroservice.Models;
using UserMicroservice.Repository;

namespace UserMicroservice
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<UserDbContext>(i => i.UseSqlServer
            (builder.Configuration.GetConnectionString("UserDbConnectionString")));

            builder.Services.AddTransient<UserDbContext>();
            builder.Services.AddTransient<UserRepository>(i => new UserRepository(i.GetRequiredService<UserDbContext>()));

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
