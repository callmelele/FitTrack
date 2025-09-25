using Microsoft.AspNetCore.Mvc;
using System.Data;

using System.Data.SqlClient;
using System;

namespace FitTrack.ViewComponents
{
    public class ShowCurrentÖvningarViewComponent : ViewComponent
    {
        private readonly IWebHostEnvironment environment;
        public ShowCurrentÖvningarViewComponent(IWebHostEnvironment env)
        {
            environment = env;
        }

        private string GetConnectionString(string databaseFileName)
        {
            return environment.IsDevelopment()
                ? @$"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={environment.ContentRootPath}\{databaseFileName};Integrated Security=True;Connect Timeout=15"
                : @$"Data Source=.\SQLEXPRESS;Integrated Security=SSPI;AttachDBFilename={environment.ContentRootPath}\{databaseFileName};User Instance=true;Connect Timeout=15";
        }
        public IViewComponentResult Invoke(int cwoid)
        {
            DataTable localTbl = new();
            using SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf"));

            string query = @"
                SELECT Övningar.ÖID, Övningsnamn, Beskrivning, muskelgrupp
                FROM ÖvnPass
                INNER JOIN Övningar ON ÖvnPass.ÖID = Övningar.ÖID
                WHERE ÖvnPass.CWOID = @CWOID";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CWOID", cwoid);

            SqlDataAdapter sqlDa = new SqlDataAdapter(command);
            connection.Open();
            sqlDa.Fill(localTbl);

            return View(localTbl);
        }

    }
}
