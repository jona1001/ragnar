
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Ragnar.Data;
using Ragnar.Services;

namespace Ragnar
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using var db = new AppDbContext();
            db.Database.Migrate();

            var userService = new UserService(db);
            if (!db.Users.Any())
            {
                userService.AddUser("admin", "Admin123");
                userService.AddUser("user", "User123");
            }
        }
    }
}


