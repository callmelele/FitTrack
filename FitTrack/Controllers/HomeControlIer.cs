using System.Diagnostics;
using FitTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;


namespace FitTrack.Controllers 
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment environment;


        public HomeController(IWebHostEnvironment env)
        {
            environment = env;
        }

        private string GetConnectionString(string databaseFileName)
        {
            return environment.IsDevelopment()
                ? @$"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={environment.ContentRootPath}\{databaseFileName};Integrated Security=True;Connect Timeout=15"
                : @$"Data Source=.\SQLEXPRESS;Integrated Security=SSPI;AttachDBFilename={environment.ContentRootPath}\{databaseFileName};User Instance=true;Connect Timeout=15";
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult HomePage()
        {
			DataTable localTbl = new DataTable();
			using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))

			{
				connection.Open();
				string query = "SELECT * FROM Users where PersonID = @PersonID";
				SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
				sqlDa.SelectCommand.Parameters.AddWithValue("@PersonID", HttpContext.Session.GetInt32("_personID"));
				sqlDa.Fill(localTbl);
			}

			ViewData["Inloggad"] = HttpContext.Session.GetString(Inloggad) ?? "no";
			return View(localTbl);
        }

        public ActionResult BrowsePlans()
        {
            DataTable localTbl = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = @"
                 SELECT Pass.CWOID, Pass.woTitle, Pass.passfoto, Users.Förnamn, Users.Username, Users.Picture
                 FROM Pass
                 INNER JOIN Users ON Pass.PersonID = Users.PersonID";

                SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
                sqlDa.Fill(localTbl);
            }
            return View(localTbl);
        }

        public ActionResult ViewWO(int id)
        {
            DataTable localTbl = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = @"
                SELECT ÖvnPass.ÖID, ÖvnPass.CWOID, Övningar.Övningsnamn, Övningar.reps, Övningar.muskelgrupp, 
                       Pass.woTitle, Pass.passfoto, Pass.StartDatum,
                       Users.Förnamn, Users.Username
                FROM ÖvnPass
                INNER JOIN Övningar ON ÖvnPass.ÖID = Övningar.ÖID
                INNER JOIN Pass ON ÖvnPass.CWOID = Pass.CWOID
                INNER JOIN Users ON Pass.PersonID = Users.PersonID
                WHERE ÖvnPass.CWOID = @studsboll";


                SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
                sqlDa.SelectCommand.Parameters.AddWithValue("@studsboll", id);
                sqlDa.Fill(localTbl);
                if (localTbl.Rows.Count == 0)
                {
                    return RedirectToAction("HomePage");
                }
            }
            return View(localTbl);
        }



        [HttpGet]
        public JsonResult Search(string query)
        {
            DataTable localTbl = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string sqlQuery = @"
            SELECT Pass.CWOID, Pass.woTitle, Pass.passfoto, Users.Förnamn, Users.Username, Users.Picture
            FROM Pass
            INNER JOIN Users ON Pass.PersonID = Users.PersonID
            WHERE Pass.woTitle LIKE @Query 
               OR Users.Förnamn LIKE @Query 
               OR Users.Username LIKE @Query";
                SqlDataAdapter sqlDa = new SqlDataAdapter(sqlQuery, connection);
                sqlDa.SelectCommand.Parameters.AddWithValue("@Query", "%" + query + "%");
                sqlDa.Fill(localTbl);
            }

            var results = new List<object>();
            foreach (DataRow row in localTbl.Rows)
            {
                results.Add(new
                {
                    CWOID = row["CWOID"].ToString(),
                    woTitle = row["woTitle"].ToString(),
                    passfoto = row["passfoto"].ToString(),
                    fornamn = row["Förnamn"].ToString(),
                    username = row["Username"].ToString(),
                    picture = row["Picture"].ToString()
                });
            }

            return Json(results);
        }




        public ActionResult LogIn()
        {
            return View();
        }
		public ActionResult CreateWo()
		{
			return View();
		}

        public ActionResult Settings()
        {
            return View();
        }


        [HttpPost]
		public ActionResult CreateWo(IFormFile file)
		{
			using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
			{
				connection.Open();
				string query = "INSERT INTO Pass (woTitle, passfoto, PersonID, StartDatum) VALUES(@woTitle, @passfoto, @PersonID, @tid)";
				SqlCommand sqlCmd = new SqlCommand(query, connection);

				sqlCmd.Parameters.AddWithValue("@woTitle", Request.Form["woTitle"].ToString());
				sqlCmd.Parameters.AddWithValue("@PersonID", HttpContext.Session.GetInt32("_personID"));
                sqlCmd.Parameters.AddWithValue("@tid", DateTime.Now);


                if (file == null)
				{
					sqlCmd.Parameters.AddWithValue("@passfoto", "dummy.png");
					sqlCmd.ExecuteReader();
				}
				else
				{
					
					sqlCmd.Parameters.AddWithValue("@passfoto", file.FileName);
					var filePath = Path.Combine(this.environment.ContentRootPath, "wwwroot/Images/", file.FileName);
					using var stream = System.IO.File.Create(filePath);
					file.CopyTo(stream);
					sqlCmd.ExecuteReader();

				}
			}
			return RedirectToAction("ExercisePlanner");
		}

        public ActionResult ExercisePlanner()
        {
            DataTable passTable = new DataTable();
            int? personID = HttpContext.Session.GetInt32("_personID");

            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();

                string passQuery = "SELECT * FROM Pass WHERE PersonID = @PersonID";
                SqlDataAdapter passAdapter = new SqlDataAdapter(passQuery, connection);
                passAdapter.SelectCommand.Parameters.AddWithValue("@PersonID", personID);
                passAdapter.Fill(passTable);

                //string userQuery = "SELECT Förnamn, picture FROM Users WHERE PersonID = @PersonID";
                //SqlCommand userCmd = new SqlCommand(userQuery, connection);
                //userCmd.Parameters.AddWithValue("@PersonID", personID);

                //using (SqlDataReader reader = userCmd.ExecuteReader())
                //{
                //    if (reader.Read())
                //    {
                //        ViewData["Firstname"] = reader["Förnamn"].ToString();
                //        ViewData["Picture"] = reader["@Picture"].ToString();
                //    }
                //}
            }

            return View(passTable);
        }

        public ActionResult EditWO(int id)
        {
            DataTable localTbl = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = "SELECT * FROM Övningar";
                SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
                sqlDa.Fill(localTbl);
            }

            ViewBag.CWOID = id; 
            return View(localTbl);
        }


        [HttpPost]
        public IActionResult InsertExercise(int oid, int cwoid, int RepsID, int SetsID)
        {
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = "INSERT INTO ÖvnPass (ÖID, CWOID, RepsID, SetsID) VALUES (@ÖID, @CWOID, @RepsID, @SetsID)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ÖID", oid);
                    command.Parameters.AddWithValue("@CWOID", cwoid);
                    command.Parameters.AddWithValue("@RepsID", RepsID);
                    command.Parameters.AddWithValue("@SetsID", SetsID);
                    command.ExecuteNonQuery();
                }
            }

            return RedirectToAction("EditWO", new { id = cwoid });
        }

        public IActionResult EditProfile()
        {
            DataTable userTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE PersonID = @PersonID";
                SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
                sqlDa.SelectCommand.Parameters.AddWithValue("@PersonID", HttpContext.Session.GetInt32("_personID"));
                sqlDa.Fill(userTable);
            }
            return View(userTable);
        }

        [HttpPost]
        public IActionResult EditProfile(string Förnamn, string Username, string PSW, IFormFile Picture)
        {
            int? personID = HttpContext.Session.GetInt32("_personID");
            string pictureFileName = "dummy.png";

            if (Picture != null && Picture.Length > 0)
            {
                pictureFileName = Picture.FileName;
                var filePath = Path.Combine(environment.ContentRootPath, "wwwroot/Images/", pictureFileName);
                using var stream = System.IO.File.Create(filePath);
                Picture.CopyTo(stream);
            }

            using (var connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                var cmd = new SqlCommand("UPDATE Users SET Förnamn = @Förnamn, Username = @Username, PSW = @PSW, Picture = @Picture WHERE PersonID = @PersonID", connection);
                cmd.Parameters.AddWithValue("@Förnamn", Förnamn);
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@PSW", PSW);
                cmd.Parameters.AddWithValue("@Picture", pictureFileName);
                cmd.Parameters.AddWithValue("@PersonID", personID);
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Profile");
        }

        [HttpPost]
        public IActionResult UpdateRepsSets(int oid, int cwoid, int RepsID, int SetsID)
        {
            using var conn = new SqlConnection(GetConnectionString("FitTracker.mdf"));
            conn.Open();

            var cmd = new SqlCommand(@"
                UPDATE ÖvnPass 
                SET RepsID = @RepsID, SetsID = @SetsID
                WHERE ÖID = @oid AND CWOID = @cwoid", conn);

            cmd.Parameters.AddWithValue("@RepsID", RepsID);
            cmd.Parameters.AddWithValue("@SetsID", SetsID);
            cmd.Parameters.AddWithValue("@oid", oid);
            cmd.Parameters.AddWithValue("@cwoid", cwoid);

            cmd.ExecuteNonQuery();

            return RedirectToAction("EditWO", new { id = cwoid });
        }

        public IActionResult GetFilteredÖvningar(string muskelgrupp, int cwoid)
        {
            return ViewComponent("GetÖvningar", new { muskelgrupp = muskelgrupp, cwoid = cwoid });
        }


        [HttpPost]
        public IActionResult RemoveExerciseFromWorkout(int oid, int cwoid)
        {
            using (var connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                var cmd = new SqlCommand("DELETE FROM ÖvnPass WHERE ÖID = @oid AND CWOID = @cwoid", connection);
                cmd.Parameters.AddWithValue("@oid", oid);
                cmd.Parameters.AddWithValue("@cwoid", cwoid);
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("EditWO", new { id = cwoid });
        }


        public IActionResult DeleteWO(int id)
        {
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();

                string deleteÖvnPassQuery = "DELETE FROM ÖvnPass WHERE CWOID = @CWOID";
                using (SqlCommand cmd = new SqlCommand(deleteÖvnPassQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@CWOID", id);
                    cmd.ExecuteNonQuery();
                }

                string deletePassQuery = "DELETE FROM Pass WHERE CWOID = @CWOID";
                using (SqlCommand cmd = new SqlCommand(deletePassQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@CWOID", id);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("ExercisePlanner");
        }



        [HttpPost]
        public IActionResult AddExercise(int exerciseValue, int cwoid)
        {
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();

                var sql = "INSERT INTO ÖvnPass (ÖID, CWOID) VALUES (@ÖID, @CWOID)";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ÖID", exerciseValue);
                    command.Parameters.AddWithValue("@CWOID", cwoid);
                    command.ExecuteNonQuery();
                }
            }

            return RedirectToAction("EditWO", new { id = cwoid });
        }


        public ActionResult StartWO(int id)
        {
            DataTable exercises = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = @"
            SELECT ÖvnPass.ÖID, ÖvnPass.CWOID, Övningar.Övningsnamn, Övningar.reps, Övningar.muskelgrupp, 
                   Pass.woTitle, Pass.passfoto, Pass.StartDatum,
                   Users.Förnamn, Users.Username
            FROM ÖvnPass
            INNER JOIN Övningar ON ÖvnPass.ÖID = Övningar.ÖID
            INNER JOIN Pass ON ÖvnPass.CWOID = Pass.CWOID
            INNER JOIN Users ON Pass.PersonID = Users.PersonID
            WHERE ÖvnPass.CWOID = @CWOID";
                SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
                sqlDa.SelectCommand.Parameters.AddWithValue("@CWOID", id);
                sqlDa.Fill(exercises);
            }
            ViewBag.CWOID = id;
            return View(exercises); // Return the DataTable to your Razor view
        }

        public ActionResult Register()
        {
            return View();
        }

        public ActionResult Profile()
        {
            DataTable userTable = new DataTable();
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE PersonID = @PersonID";
                SqlDataAdapter sqlDa = new SqlDataAdapter(query, connection);
                sqlDa.SelectCommand.Parameters.AddWithValue("@PersonID", HttpContext.Session.GetInt32("_personID"));
                sqlDa.Fill(userTable);
            }
            return View(userTable);
        }


        [HttpPost]
        public ActionResult Register(IFormFile file)
        {
            using (SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                connection.Open();
                string query = "INSERT INTO Users (Förnamn, Username, PSW, Picture) VALUES(@Firstname, @Usern, @Pswd, @Picture)";
                SqlCommand sqlCmd = new SqlCommand(query, connection);
                sqlCmd.Parameters.AddWithValue("@Firstname", Request.Form["Förnamn"].ToString());
                sqlCmd.Parameters.AddWithValue("@Usern", Request.Form["Username"].ToString());
                sqlCmd.Parameters.AddWithValue("@Pswd", Request.Form["Password"].ToString());

                if (file == null)
                {
                    sqlCmd.Parameters.AddWithValue("@Picture", "dummy.png");
                    sqlCmd.ExecuteReader();
                }
                else
                {
                    sqlCmd.Parameters.AddWithValue("@Picture", file.FileName);
                    var filePath = Path.Combine(environment.ContentRootPath, "wwwroot/Images/", file.FileName);

                    using var stream = System.IO.File.Create(filePath);
                    file.CopyTo(stream);
                    sqlCmd.ExecuteReader();

                }
            }
            return RedirectToAction("LogIn");
        }

        public const string UserID = "_personID";
        public const string UserName = "_Username";
        public const string Inloggad = "_InloggStatus";
		public const string Profilfoto = "_Profilfoto";


		[HttpPost]
        public IActionResult LogIn_check()
        {
            DataTable Users = new DataTable();
            using (SqlConnection sqlCon = new SqlConnection(GetConnectionString("FitTracker.mdf")))
            {
                sqlCon.Open();
                string query = "SELECT * FROM Users WHERE Username = @Usern AND PSW = @Pswd";
                SqlDataAdapter sqlDa = new SqlDataAdapter(query, sqlCon);
                sqlDa.SelectCommand.Parameters.AddWithValue("@Usern", Request.Form["Username"].ToString());
                sqlDa.SelectCommand.Parameters.AddWithValue("@Pswd", Request.Form["Password"].ToString());

                sqlDa.Fill(Users);
            }

            if (Users.Rows.Count > 0)
            {
                HttpContext.Session.SetInt32(UserID, (int)Users.Rows[0]["PersonID"]);
                //HttpContext.Session.SetString(UserName, (string)Users.Rows[0]["Username"]);
				HttpContext.Session.SetString(Profilfoto, (string)Users.Rows[0]["Picture"]);
				HttpContext.Session.SetString(Inloggad, "yes");
				//ViewData["PersonID"] = HttpContext.Session.GetInt32("_personID");
				//ViewData["Username"] = HttpContext.Session.GetString("_Uname");
				//ViewData["text"] = HttpContext.Session.GetString("_Profilfoto");
				//ViewData["text"] = "logged In";
				return RedirectToAction("HomePage");

            }
            else
            {
                ViewData["text"] = "ej inloggad";
                return RedirectToAction("LogIn");
            }
        }

		public ActionResult LogOut()
		{
			HttpContext.Session.Clear();
            HttpContext.Session.SetString(Inloggad, "no");
            return RedirectToAction("Index");
		}


		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
