using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using victorinacisharp.Models;


namespace victorinacisharp.Services
{
    class AuthService
    {
        private const string FileName = "Data/users.json";
        private List<User> users;

        public AuthService()
        {
            Directory.CreateDirectory("Data");
            users = File.Exists(FileName)
                ? JsonSerializer.Deserialize<List<User>>(File.ReadAllText(FileName))
                : new List<User>();
        }

        public User Login()
        {
            Console.Write("Логин: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            return users.FirstOrDefault(u => u.Login == login && u.Password == pass);
        }

        public void Register()
        {
            Console.Write("Логин: ");
            string login = Console.ReadLine();

            if (users.Any(u => u.Login == login))
            {
                Console.WriteLine("Логин уже существует!");
                return;
            }

            Console.Write("Пароль: ");
            string pass = Console.ReadLine();
            Console.Write("Дата рождения (yyyy-mm-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            users.Add(new User
            {
                Login = login,
                Password = pass,
                BirthDate = date
            });

            Save();
        }

        private void Save()
        {
            File.WriteAllText(FileName,
                JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}
