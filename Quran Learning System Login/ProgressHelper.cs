using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quran_Learning_System_Login
{
    internal class ProgressHelper
    {
        static string conStr =
        @"Data Source=.\SQLEXPRESS;
        Initial Catalog=QuranLearningSystem;
        Integrated Security=True;
        TrustServerCertificate=True";

        public static void SetStatus(int surahIndex, int status)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string q = @"
                IF EXISTS (SELECT 1 FROM UserProgress WHERE UserId=@u AND SurahIndex=@s)
                 UPDATE UserProgress SET Status=@st
                 WHERE UserId=@u AND SurahIndex=@s
                ELSE
                 INSERT INTO UserProgress (UserId, SurahIndex, Status)
                  VALUES (@u, @s, @st)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@u", Session.UserId);
                cmd.Parameters.AddWithValue("@s", surahIndex);
                cmd.Parameters.AddWithValue("@st", status);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
