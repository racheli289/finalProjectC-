using DAL_interfaces;
using Microsoft.Data.SqlClient;
using YZ_Entities;

namespace DALByADO_SQL_DB
{
    public class CategoryDal: ICategoryDal
    {
      //  static string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=M:\\000000000000מחשבים לא מתוגבר שנה ב\\תלמידות\\הני\\c#\\Yedidim_Solution\\VolunteerDB.mdf;Integrated Security=True;Connect Timeout=30";
        static string connectionString = Common.ConnectionString;
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            SqlConnection conn = new SqlConnection();
            // conn.ConnectionString = new Common().ConnectionString;
            conn.ConnectionString = connectionString;
            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            command.CommandText = $"SELECT * FROM Categories";
            try
            {
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Category c = new Category()
                    {
                        IdCategory = (int)reader["CategoryID"],
                        readingType=(ReadingType)(reader["CategoryName"])
                    };
                   
                    categories.Add(c);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("something went wrong");
                throw;
            }

            return categories;
        }
    }
}

