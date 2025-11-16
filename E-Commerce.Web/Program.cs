using E_Commerce.Domain.Contracts; 
using ECommerce.Persistence.Data.DataSeed;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using E_Commerce.Web.Extensions;
using System.Threading.Tasks;
using ECommerce.Persistence.Repositories;
using ECommerce.Services.Abstraction;
using ECommerce.Services;
using AutoMapper;
using ECommerce.Services.MappingProfiles;

namespace E_Commerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            #region Add services to the container
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDataInitializer,DataInitializer>();
            builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
            builder.Services.AddScoped<IProductService,ProductService>();

            //builder.Services.AddAutoMapper(X=>X.AddProfile<ProductProfile>());
            //builder.Services.AddTransient<ProductPictureUrlResolver>();
            //builder.Services.AddAutoMapper(X=>X.LicenseKey="",typeof(ServiceAssemplyRefernce).Assembly);
            builder.Services.AddAutoMapper(typeof(ServiceAssemplyRefernce).Assembly);



            #endregion

            var app = builder.Build();

            #region DataSeeding
            await app.MigrateDatabaseAsync();
            await app.SeedDatabaseAsync();



            #endregion 


            #region Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseAuthorization();

            app.MapControllers(); 
            #endregion

           await app.RunAsync();


        }
    }
}
