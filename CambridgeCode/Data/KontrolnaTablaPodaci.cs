using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CambridgeCode.Data
{
    internal class KontrolnaTablaPodaci
    {
        public static DataSet UcitajPodatke()
        {
            DataSet skupPodataka = new DataSet();

            using (SqlConnection konekcija =
                   DatabaseConnection.GetConnection())
            {
                string selectStatistika =
                    "SELECT " +
                    "(SELECT COUNT(*) FROM dbo.polaznik) AS BrojPolaznika, " +
                    "(SELECT COUNT(*) FROM dbo.kurs) AS BrojKurseva, " +
                    "(SELECT COUNT(*) FROM dbo.predavac) AS BrojPredavaca";

                using (SqlDataAdapter adapterStatistika =
                       new SqlDataAdapter(selectStatistika, konekcija))
                {
                    adapterStatistika.Fill(
                        skupPodataka, "statistika");
                }

                string selectKursevi =
                    "SELECT kursId, naziv, jezik " +
                    "FROM dbo.kurs ORDER BY kursId";

                using (SqlDataAdapter adapterKursevi =
                       new SqlDataAdapter(selectKursevi, konekcija))
                {
                    adapterKursevi.Fill(
                        skupPodataka, "kursevi");
                }
            }

            return skupPodataka;
        }
    }
}
