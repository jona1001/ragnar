
using System.Collections.Generic;
using System.Linq;
using Ragnar.Data;
using Ragnar.Models;

namespace Ragnar.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) => _db = db;

        public List<User> GetAllUsers() => _db.Users.OrderBy(u => u.Username).ToList();

        public User? FindByUsername(string username) =>
            _db.Users.FirstOrDefault(u => u.Username == username && u.IsActive);

        public void AddUser(string username, string password)
        {
            var exists = _db.Users.Any(u => u.Username == username);
            if (exists) throw new System.InvalidOperationException("El usuario ya existe.");

            var user = new User
            {
                Username = username,
                PasswordHash = PasswordHasher.Hash(password),
                IsActive = true
            };
            _db.Users.Add(user);
            _db.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user is null) return;
            _db.Users.Remove(user);
            _db.SaveChanges();
        }

        public void ToggleActive(int id)
        {
            var user = _db.Users.Find(id);
            if (user is null) return;
            user.IsActive = !user.IsActive;
            _db.SaveChanges();
        }
    }
}


