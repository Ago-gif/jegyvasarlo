using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; // Add this using directive

namespace jegyvasarlo
{
    public static class Userhelper // Add static class wrapper
    {
        private static string filePath = "vasarlasok.txt";

        public static void SaveUser(string nev, string email, string eloadas, int darab, int osszeg)
        {
            string record = $"{nev};{email};{eloadas};{darab};{osszeg}";
            File.AppendAllText(filePath, record + Environment.NewLine);
        }

        public static List<User> LoadUsers()
        {
            var users = new List<User>();
            if (!File.Exists(filePath))
                return users;

            foreach (var line in File.ReadAllLines(filePath))
            {
                var parts = line.Split(';');
                if (parts.Length == 5)
                {
                    users.Add(new User
                    {
                        nev = parts[0],
                        email = parts[1],
                        eloadas = parts[2],
                        darab = int.Parse(parts[3]),
                        osszeg = int.Parse(parts[4])
                    });
                }
            }

            return users;
        }
    }
}