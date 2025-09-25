using Microsoft.AspNetCore.Mvc;
using System.Data;

using System.Data.SqlClient;
using System;

namespace FitTrack.ViewComponents
{
    public class GetRepsViewComponent : ViewComponent
    {
        private readonly IWebHostEnvironment environment;
        public GetRepsViewComponent(IWebHostEnvironment env)
        {
            environment = env;
        }

        private string GetConnectionString(string databaseFileName)
        {
            return environment.IsDevelopment()
                ? @$"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={environment.ContentRootPath}\{databaseFileName};Integrated Security=True;Connect Timeout=15"
                : @$"Data Source=.\SQLEXPRESS;Integrated Security=SSPI;AttachDBFilename={environment.ContentRootPath}\{databaseFileName};User Instance=true;Connect Timeout=15";
        }
        public IViewComponentResult Invoke()
        {
            DataTable localTbl = new();
            using SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf"));

            SqlDataAdapter sqlDa = new("SELECT * FROM Reps", connection);
            connection.Open();
            sqlDa.Fill(localTbl);

            return View(localTbl);
        }
    }
}
