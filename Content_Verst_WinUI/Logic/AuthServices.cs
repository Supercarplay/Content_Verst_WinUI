using Content_Verst_WinUI.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Windows.System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Content_Verst_WinUI.Logic
{
    internal class AuthServices
    {
        private readonly Database db;
        public AuthServices(Database database){
            db=database;
        }

        private readonly string settingsPath = Path.Combine(AppContext.BaseDirectory, "Settings.ini");

        public async Task<int?> Authenticate(string login, string password)
        {
            await using var connection = await db.GetConnectionAsync();
            string query = @"
                SELECT ID, Name_Users, Password_Users 
                FROM Login
                WHERE Name_Users=@login";

            password = HashPassword(password);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@login", login);

            using var reader = await command.ExecuteReaderAsync();
            if (reader.Read()) {
                string dbPassword=reader["Password_Users"].ToString();
                if (dbPassword == password)
                {
                    int ID = Convert.ToInt32(reader["ID"]);
                    return ID;
                }
            }
            return null;
        }

        public async Task<bool> Registration(string login, string password)
        {
            await using var connection = await db.GetConnectionAsync();

            bool status = await ExistsUser(login);
            if (status) {
                return false;
            }


            string query = @"INSERT INTO Login (Name_Users, Password_Users) 
                            Values (@login, @password)";

            password = HashPassword(password);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@login", login);
            command.Parameters.AddWithValue("@password", password);

            var resultAdd = await command.ExecuteNonQueryAsync();
            if (resultAdd!=0)
            {
                return true;
            }
            return false;
        }

        private async Task<bool> ExistsUser(string login)
        {
            await using var connection = await db.GetConnectionAsync();
            string query = @"SELECT 1
                            FROM Login
                            WHERE Name_Users=@login";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@login", login);
            var reader = await command.ExecuteScalarAsync();
            if (reader!=null) {
                return true;
            }
            return false;
        }

        private string HashPassword(string password)
        {
            string salt = "Content_Verst_Salt";
            string saltedPassword = password + salt;
            byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword);
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hash).ToLower();
            }
        }

        public async void writeData(string login, string password, bool IsChecked)
        {
            await using StreamWriter file = new StreamWriter(settingsPath, false, Encoding.UTF8);
            await file.WriteLineAsync("Login: "+login);
            await file.WriteLineAsync("Password: " + password);
            await file.WriteLineAsync("Checked: " + IsChecked);
        }

        public string[] readData()
        {
            string[] data = new string[3];
            if (!File.Exists(settingsPath)){ 
                return data;
            }
            using StreamReader file = new StreamReader(settingsPath);
            string line;

            while ((line = file.ReadLine()) != null)
            {
                const string loginPrefix = "Login: ";
                const string passwordPrefix = "Password: ";
                const string CheckedPrefix = "Checked: ";

                if (line.StartsWith(loginPrefix))
                {
                    data[0] = line.Substring(loginPrefix.Length);
                }
                else if (line.StartsWith(passwordPrefix))
                {
                    data[1] = line.Substring(passwordPrefix.Length);
                }
                else if (line.StartsWith(CheckedPrefix)) {
                    data[2] = line.Substring(CheckedPrefix.Length);
                }
            }

            return data;
        }
    }
}