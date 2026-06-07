using DAL_interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using YZ_Entities;
using static Azure.Core.HttpHeader;

namespace DALByADO_SQL_DB
{
    public class CallsDAL : IcallDal
    {
       // static string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=M:\\!!מחשבים לא מתוגבר שנה ב\\תלמידות\\הני\\c#\\Yedidim_Solution\\VolunteerDB.mdf;Integrated Security=True;Connect Timeout=30";
        static string connectionString = Common.ConnectionString;
        //קבלת כל הקריאות
        public List<Call> GetAllCallswithouVolunteer()
        {
            List<Call> calls = new List<Call>();
            string query = "SELECT * from calls where IdVolunteer is null";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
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
                            category = new Category()
                            {
                                IdCategory = (int)reader["CategoryId"]
                            }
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

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SELECT * FROM Calls WHERE CategoryId=@idCategory", conn))
            {
                command.Parameters.AddWithValue("@idCategory", idCategory);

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
                            TargeTime = (DateTime)reader["TargeTime"],
                            category = new Category()
                            {
                                IdCategory = (int)reader["CategoryId"]
                            }
                        };
                        calls.Add(c);
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("something went wrong");
                    throw;
                }
            }

            return calls;
        }

        //הוספת קריאה
        public void InsertCall(Call c)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = conn;

                command.CommandText =
                    "INSERT INTO Calls (Description,FullAddress,OpenTime,TargeTime,CategoryID) " +
                    "VALUES (@Description,@FullAddress,@OpenTime,@TargeTime,@CategoryID)";

                command.Parameters.AddWithValue("@Description", c.Description);
                command.Parameters.AddWithValue("@FullAddress", c.AdressCall);
                command.Parameters.AddWithValue("@OpenTime", c.DateCreated);
                command.Parameters.AddWithValue("@TargeTime", c.TargeTime);
                command.Parameters.AddWithValue("@CategoryID", c.category.IdCategory);

                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    Console.WriteLine("Call was added successfully");
                }
                catch (Exception)
                {
                    Console.WriteLine("something went wrong");
                    throw;
                }
            }
        }

        //עדכון קריאה למשתמש
        public bool UpdateCall(int idVolunteer, int idCall)
        {
            string query = "UPDATE Calls SET IdVolunteer=@idVolunteer WHERE CallID=@idCall";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idVolunteer", idVolunteer);
                    cmd.Parameters.AddWithValue("@idCall", idCall);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}