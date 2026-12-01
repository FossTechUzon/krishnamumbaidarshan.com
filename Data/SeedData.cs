using System;
using System.Linq;
using FossTech.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FossTech.Areas.FossTech.Models;

namespace FossTech.Data
{
    public static class SeedData
    {
        public static async void InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Run dynamic schema updates for MumbaiDarshanTravels
            SafeAddColumn(context, "MumbaiDarshanTravels", "DetailedDescription", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "BestTimeToVisit", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "Duration", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "LocationName", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "Timings", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "EntryFee", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "MapEmbedUrl", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "VideoUrl", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "Highlights", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "TravelerTips", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "ActivitiesJson", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "ItineraryJson", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "MumbaiDarshanTravels", "Rating", "FLOAT NOT NULL DEFAULT 4.8");
            SafeAddColumn(context, "MumbaiDarshanTravels", "ReviewsCount", "INT NOT NULL DEFAULT 120");
            SafeAddColumn(context, "MumbaiDarshanTravels", "GalleryImages", "NVARCHAR(MAX) NULL");

            // Run dynamic schema updates for FAQs
            SafeAddColumn(context, "FAQs", "Font", "NVARCHAR(MAX) NULL");
            SafeAddColumn(context, "FAQs", "Img", "NVARCHAR(MAX) NULL");

            //await context.Database.EnsureDeletedAsync();

            // await context.Database.EnsureCreatedAsync();


            // await context.SaveChangesAsync();

           

            if (!context.Users.Any())
            {

                ApplicationUser user = new ApplicationUser
                {
                    FirstName = "Fosstech",
                    LastName = "Dashboard",
                    Email = "superdashboard@fosstech.co",
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = "superdashboard@fosstech.co",
                    PhoneNumber = "+919820787902"
                };


                var adminUser = await userManager.CreateAsync(user, "Dashboard@0207");

                if (adminUser.Succeeded)
                {

                    await roleManager.CreateAsync(new IdentityRole()
                    {
                        Name = "Admin"
                    });
                    await roleManager.CreateAsync(new IdentityRole()
                    {
                        Name = "User"
                    });

                    await userManager.AddToRoleAsync(user, "Admin");
                }

                await context.SaveChangesAsync();
            }

            if (!context.Pages.Any())
            {
                context.Add(new Page()
                {
                    Name = "return-policy",
                    Slug = "return-policy",
                    Content = "Return Policy Content",
                    Order = 1,
                });
                context.Add(new Page()
                {
                    Name = "privacy-policy",
                    Slug = "privacy-policy",
                    Content = "privacy policy Content",
                    Order = 1,
                });
                context.Add(new Page()
                {
                    Name = "terms-and-conditions",
                    Slug = "terms-and-conditions",
                    Content = "terms-and-conditions",
                    Order = 1,
                });

                await context.SaveChangesAsync();
            }

            if (!await context.WebSettings.AnyAsync())
            {
                context.Add(new WebSetting());
                await context.SaveChangesAsync();

            }
        }

        private static void SafeAddColumn(DbContext context, string tableName, string columnName, string columnType)
        {
            var conn = context.Database.GetDbConnection();
            var connectionWasOpen = conn.State == System.Data.ConnectionState.Open;
            if (!connectionWasOpen) conn.Open();
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
                        IF NOT EXISTS (
                            SELECT * FROM sys.columns 
                            WHERE object_id = OBJECT_ID(N'{tableName}') AND name = N'{columnName}'
                        )
                        BEGIN
                            ALTER TABLE [{tableName}] ADD [{columnName}] {columnType};
                        END";
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                if (!connectionWasOpen) conn.Close();
            }
        }
    }
}
