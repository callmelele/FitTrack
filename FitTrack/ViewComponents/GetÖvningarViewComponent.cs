using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using System;

namespace FitTrack.ViewComponents
{
    public class GetÖvningarViewComponent : ViewComponent
    {
        private readonly IWebHostEnvironment environment;
        public GetÖvningarViewComponent(IWebHostEnvironment env)
        {
            environment = env;
        }

        private string GetConnectionString(string databaseFileName)
        {
            return environment.IsDevelopment()
                ? @$"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={environment.ContentRootPath}\{databaseFileName};Integrated Security=True;Connect Timeout=15"
                : @$"Data Source=.\SQLEXPRESS;Integrated Security=SSPI;AttachDBFilename={environment.ContentRootPath}\{databaseFileName};User Instance=true;Connect Timeout=15";
        }

        public IViewComponentResult Invoke(string muskelgrupp = "all", int cwoid = 0)
        {
            DataTable localTbl = new();
            using SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf"));

            string query = muskelgrupp == "all"
                ? "SELECT * FROM Övningar"
                : "SELECT * FROM Övningar WHERE muskelgrupp = @muskelgrupp";

            SqlDataAdapter sqlDa = new(query, connection);
            if (muskelgrupp != "all")
                sqlDa.SelectCommand.Parameters.AddWithValue("@muskelgrupp", muskelgrupp);

            connection.Open();
            sqlDa.Fill(localTbl);

            ViewBag.CWOID = cwoid;
            return View(localTbl);
        }
    }
}
