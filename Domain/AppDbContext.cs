using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyCompany.Domain.Entities;

namespace MyCompany.Domain
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<Service> Services { get; set; } 

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
        
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            string adminName = "admin";
            string roleAdminId = "f7d2a9b4-8c31-4e2b-a519-0f6d7e2c8a41"; //guid
            string userAdminId = "38b2591d-6a4e-4f32-8497-7f918c5e3204"; //guid

            //добавляем роль админа
            builder.Entity<IdentityRole>().HasData(new IdentityRole()
            {
                Id = roleAdminId,
                Name = adminName,
                NormalizedName = adminName.ToUpper(),
                ConcurrencyStamp = "6ac343b0-00ef-4a1c-8f64-68daaca77b5b" //guid
            });

            //добавляем один объект identityuser как админа 

            builder.Entity<IdentityUser>().HasData(new IdentityUser()
            {
                Id = userAdminId,
                UserName = adminName,
                NormalizedUserName = adminName.ToUpper(),
                Email = "admin@admin.ru",
                NormalizedEmail = "admin@admin.ru",
                EmailConfirmed = true, //типа почта уже подтвеждена
                //PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(new IdentityUser(), adminName),
                PasswordHash = "AQAAAAIAAYagAAAAEN8+GACl9spOBeXaYYpNOkl8/xFhecgmjFzFv4hXynLC3QNbMAKeHvLOaywIrBaUmA==", //хардкод
                SecurityStamp = string.Empty, //строка которая меняется каждый раз когда меняется пароль
                PhoneNumberConfirmed = true, //типа номер уже подтвержден
                ConcurrencyStamp = "08beacc0-38dd-42a9-82c1-c3706a0cf19e" //guid
            });


            //связываем объект identityuser с ролью админа
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>()
            {
                RoleId = roleAdminId,
                UserId = userAdminId
            });
        }

    }
}
