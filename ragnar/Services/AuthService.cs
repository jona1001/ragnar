using System;
using System.Collections.Generic;
using System.Text;
using Ragnar.Models;


namespace Ragnar.Services
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public User? User { get; set; }
    }

    public class AuthService
    {
        private readonly UserService _users;

        public AuthService(UserService users) => _users = users;

        public AuthResult Login(string username, string password)
        {
            var user = _users.FindByUsername(username);
            if (user == null)
                return new AuthResult { Success = false, Error = "Usuario no encontrado o inactivo." };

            var ok = PasswordHasher.Verify(password, user.PasswordHash);
            if (!ok)
                return new AuthResult { Success = false, Error = "Contraseña incorrecta." };

            return new AuthResult { Success = true, User = user };
        }
    }
}

