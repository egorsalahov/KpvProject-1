using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyCompany.Domain;
using MyCompany.Domain.Repositories.Abstract;
using MyCompany.Domain.Repositories.EntityFramework;
using MyCompany.Infrastructure;
using Serilog;

namespace MyCompany
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            //подключили appsettings.json в конфигурацию
            IConfigurationBuilder configurationBuilder = new ConfigurationBuilder()
                .SetBasePath(builder.Environment.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();

            //конфигурацию превращаем в c#-объект для удобства работы с ней
            IConfiguration configuration = configurationBuilder.Build();
            AppConfig appConfig = configuration.GetSection("Project").Get<AppConfig>()!;


            //подключаем конекст бд
            builder.Services.AddDbContext<AppDbContext>(x => x.UseSqlServer(appConfig.database.ConnectionString));

            //DI: репозитории бд
            builder.Services.AddTransient<IServiceCaregoriesRepository, EFServiceCategoriesRepository>();
            builder.Services.AddTransient<IServicesRepository, EFServicesRepository>();
            builder.Services.AddTransient<DataManager>();

            //настройка identity
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true; //1 юзер - 1 почта
                options.Password.RequiredLength = 6; //min длина пароля - 6
                options.Password.RequireNonAlphanumeric = false; //можно без спецсимволов
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireDigit = false;
            }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

            //настройка куки
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "myCompanyAuth";
                options.Cookie.HttpOnly = true;
                options.LoginPath = "/account/login";
                options.AccessDeniedPath = "/admin/accessdenied";
                options.SlidingExpiration = true;
            });

            //подключаем контроллеры
            builder.Services.AddControllersWithViews();

            //seriolog
            builder.Host.UseSerilog((appConfig, configuration) => configuration.ReadFrom.Configuration(appConfig.Configuration));

            //сборка, конец конфигурации
            WebApplication app = builder.Build();

            app.UseSerilogRequestLogging(); //seriolog

            if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

            app.UseStaticFiles(); //wwwroot

            app.UseRouting(); //маршрутизация

            //аут+авт
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}"); //маршрутизаця на основе контроллеров/действий


            await app.RunAsync();
        }
    }
}
