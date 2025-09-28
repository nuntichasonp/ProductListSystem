
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using products_list_api.Data;
using products_list_api.Services;

namespace products_list_api
{
    public class Program
    {
        public static void Main(string[] args)
        {


            // Add services to the container.

            var builder = WebApplication.CreateBuilder(args);

            // Controller
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ✅ Allow all CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.AllowAnyOrigin()
                                    .AllowAnyMethod()
                                    .AllowAnyHeader());
            });

            // Register Service
            builder.Services.AddScoped<IProductService, ProductService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
            }

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product List V1");
                c.RoutePrefix = string.Empty; // swagger ที่ root
            });

            // ✅ เปิดใช้ CORS
            app.UseCors("AllowAll");

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        
}
    }
}
