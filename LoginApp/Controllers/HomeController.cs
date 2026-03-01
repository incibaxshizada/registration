using LoginApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace LoginApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString = "Data Source=MyDb.db";

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            bool isValid = false;

            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                long count = (long)cmd.ExecuteScalar();
                if (count > 0) isValid = true;

                conn.Close();
            }

            if (isValid)
            {

                ViewBag.Username = username;
                return View("Dashboard");
            }
            else
            {
                ViewBag.Message = "Invalid username or password.";
                return View("Index");
            }
        }

        [HttpPost]
        public IActionResult Register(string username, string password)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();


                var checkCmd = new SqliteCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u", conn);
                checkCmd.Parameters.AddWithValue("@u", username);
                long exists = (long)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    ViewBag.Message = "Username already exists!";
                    conn.Close();
                    return View("Index");
                }

                // Insert new user
                var insertCmd = new SqliteCommand(
                    "INSERT INTO Users (Username, Password) VALUES (@u,@p)", conn);
                insertCmd.Parameters.AddWithValue("@u", username);
                insertCmd.Parameters.AddWithValue("@p", password);
                insertCmd.ExecuteNonQuery();

                conn.Close();
            }


            ViewBag.Username = username;
            return View("Dashboard");
        }
    }
}