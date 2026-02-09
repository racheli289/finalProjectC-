using DAL_interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YZ_Entities;

namespace DALByADO_SQL_DB
{
    public class CallsDAL : IcallDal
    {
        static string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=M:\\000000000000מחשבים לא מתוגבר שנה ב\\תלמידות\\הני\\c#\\Yedidim_Solution\\VolunteerDB.mdf;Integrated Security=True;Connect Timeout=30";
        //קבלת כל הקריאות
        public List<Call> GetAllCallswithouVolunteer()
        {
            List<Call> calls = new List<Call>();
            string query = $"SELECT * from calls where IdVolunteer is null";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Call c = new Call()
                        {
                            IdCall = (int)reader["CallID"],
                            Description = (string)reader["Description"],
                            AdressCall = (string)reader["FullAddress"],
                            DateCreated = (DateTime)reader["OpenTime"],
                            TargeTime = (DateTime)reader["TargeTime"],
                            category = new Category() { IdCategory = (int)reader["CategoryId"] }
                        };
                        calls.Add(c);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return calls;
        }

        //קריאות לקטגוריה

        public List<Call> GetCallsByCategory(int idCategory)
        {
            List<Call> calls = new List<Call>();
            SqlConnection conn = new SqlConnection();
            // conn.ConnectionString = new Common().ConnectionString;
            conn.ConnectionString = connectionString;
            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            command.CommandText = $"SELECT * FROM Calls WHERE CategoryId={idCategory}";
            try
            {
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Call c = new Call()
                    {
                        IdCall = (int)reader["CallID"],
                        Description = (string)reader["Description"],
                        AdressCall = (string)reader["FullAddress"],
                        DateCreated = (DateTime)reader["OpenTime"],
                        TargeTime = (DateTime)reader[""],
                        category = new Category() { IdCategory = (int)reader["CategoryId"] }
                    };
                    calls.Add(c);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("something went wrong");
                throw;
            }

            return calls;
        }
        //הסרת קריאה
        public void InsertCall(Call c)
        {

            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = connectionString;

                SqlCommand command = new SqlCommand();
                command.Connection = conn;
                command.CommandText = $"INSERT INTO Calls (Description,FullAddress,OpenTime,TargeTime,CategoryID) " +
                              $" VALUES({"'" + c.Description + "'"}, {"'" + c.AdressCall + "'"},{"'" + c.DateCreated.ToString() + "'"},{"'" + c.TargeTime.ToString() + "'"},{c.category.IdCategory})";

                try
                {
                    Console.WriteLine(command.CommandText);
                    conn.Open();
                    command.ExecuteNonQuery();
                    Console.WriteLine("Call was added successfully");
                }
                catch (Exception e)
                {
                    Console.WriteLine("something went wrong");
                    throw;
                }
            }
        }
        //עדכון קריאה למשתמש
        public bool UpdateCall(int idVolunteer, int idCall)
        {
            string query = $"update Calls set IdVolunteer={idVolunteer} where CallID={idCall}";
            try
            {
                using (SqlConnection conn = new SqlConnection())
                {
                    conn.ConnectionString = connectionString;
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Connection = conn;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
               return false;
            }
        }

    
    }

}
