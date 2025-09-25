using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using System;

namespace FitTrack.ViewComponents
{
    public class ShowRepsSetsViewComponent : ViewComponent
    {
        private readonly IWebHostEnvironment environment;

        public ShowRepsSetsViewComponent(IWebHostEnvironment env)
        {
            environment = env;
        }

        private string GetConnectionString(string databaseFileName)
        {
            return environment.IsDevelopment()
                ? @$"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={environment.ContentRootPath}\{databaseFileName};Integrated Security=True;Connect Timeout=15"
                : @$"Data Source=.\SQLEXPRESS;Integrated Security=SSPI;AttachDBFilename={environment.ContentRootPath}\{databaseFileName};User Instance=true;Connect Timeout=15";
        }

        public IViewComponentResult Invoke(int övningId, int cwoid)
        {
            DataTable localTbl = new();
            using SqlConnection connection = new SqlConnection(GetConnectionString("FitTracker.mdf"));

            SqlDataAdapter sqlDa = new SqlDataAdapter(@"
            SELECT DISTINCT ÖP.RepsID, R.Repetitioner, ÖP.SetsID, S.Sets
            FROM ÖvnPass ÖP
            JOIN Reps R ON ÖP.RepsID = R.RepsID
            JOIN Sets S ON ÖP.SetsID = S.SetsID
            WHERE ÖP.ÖID = @ÖID AND ÖP.CWOID = @CWOID", connection);


            sqlDa.SelectCommand.Parameters.AddWithValue("@ÖID", övningId);
            sqlDa.SelectCommand.Parameters.AddWithValue("@CWOID", cwoid);

            connection.Open();
            sqlDa.Fill(localTbl);

            return View(localTbl);
        }
    }
}
