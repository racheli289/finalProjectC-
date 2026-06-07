using DAL_interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
 
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using YZ_Entities;
using System.Windows;
namespace DALByADO_SQL_DB
{
    public class VolunteerDAL: IVolunteerDal
    {
       // static string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=M:\\!!מחשבים לא מתוגבר שנה ב\\תלמידות\\הני\\c#\\Yedidim_Solution\\VolunteerDB.mdf;Integrated Security=True;Connect Timeout=30";
        static string connectionString = Common.ConnectionString;
        //הוספת מתנדב
        public bool AddVolunteer(Volunteer v)
        {

            SqlConnection conn = new SqlConnection(connectionString);

            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            //command.CommandText = $"INSERT INTO Users (VolunteerID,FullName,Phone,Email, Password, Address,Role,MaxDistance,DistanceType) " +
            //    $"VALUES ({v.IdentityNumber},'{v.FullName}', {v.PhoneNumber}, '{v.Email}',{v.Password},'{v.Adress}',{v.RoleType},{v.MaximumDistance},{v.distance_Type})";

            command.CommandText = $"INSERT INTO Users (IDNumber,FullName,Phone,Email, [Password], [Address],Role,MaxDistance,DistanceType) " +
                $"VALUES ({"'"+v.IdentityNumber+"'"},{"'" + v.FullName + "'"}, {v.PhoneNumber}, {"'"+v.Email+ "'"},{"'" + v.Password + "'"},{"'" + v.Adress + "'"},{(int)v.RoleType},{v.MaximumDistance},{(int)v.distance_Type})";

            // INSERT INTO Users(FullName, Phone, Email, [Password], [Address], [Role], MaxDistance, DistanceType) VALUES('329179600', 'hh', '0504126779', 'd@gmail.com', 123, 'df', 'Volunteer', 100, 1)
            try
            {
                conn.Open();
                command.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception)
            {

                return false;

            }

            return true;

        }
        //        public bool AddVolunteer(Volunteer v)
        //{
        //    using SqlConnection conn = new SqlConnection(connectionString);
        //    using SqlCommand command = new SqlCommand();

        //    command.Connection = conn;

        //    command.CommandText =
        //        "INSERT INTO Users (IDNumber,FullName,Phone,Email,[Password],[Address],Role,MaxDistance,DistanceType) " +
        //        "VALUES (@IDNumber,@FullName,@Phone,@Email,@Password,@Address,@Role,@MaxDistance,@DistanceType)";

        //    command.Parameters.AddWithValue("@IDNumber", v.IdentityNumber);
        //    command.Parameters.AddWithValue("@FullName", v.FullName);
        //    command.Parameters.AddWithValue("@Phone", v.PhoneNumber);
        //    command.Parameters.AddWithValue("@Email", v.Email);
        //    command.Parameters.AddWithValue("@Password", v.Password);
        //    command.Parameters.AddWithValue("@Address", v.Adress);
        //    command.Parameters.AddWithValue("@Role", (int)v.RoleType);
        //    command.Parameters.AddWithValue("@MaxDistance", v.MaximumDistance);
        //    command.Parameters.AddWithValue("@DistanceType", (int)v.distance_Type);

        //    try
        //    {
        //        conn.Open();
        //        int rows = command.ExecuteNonQuery();
        //        return rows > 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        //MessageBox.Show(ex.Message);
        //        return false;
        //    }
        //}


        //מחיקת מתנדב
        public bool DeleteVolanteer(Volunteer v)
        {

            SqlConnection conn = new SqlConnection(connectionString);

            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            command.CommandText = $"DELETE FROM Users WHERE IDNumber = '{v.IdentityNumber}'";

            try
            {
                conn.Open();
                command.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception)
            {
                return false;

            }

            return true;

        }
        //שליפת מתנדב לפי תעודת זהות
        public Volunteer GetVolunteerByID(int volunteerID)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            command.CommandText = $"SELECT * FROM Users WHERE VolunteerID = {volunteerID}";

            try
            {
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();
                Volunteer v = null;
                if (reader.Read())
                {
                    v = new Volunteer();
                    v.IdVolunteer = (int)reader["VolunteerID"];
                    v.FullName = reader["FullName"].ToString();
                    v.IdentityNumber = reader["IDNumber"].ToString();
                    v.PhoneNumber = reader["Phone"].ToString();
                    v.Email = reader["Email"].ToString();
                    v.Password = reader["Password"].ToString();
                    v.Adress = reader["Address"].ToString();
                    v.Longitude = reader["Longitude"] != DBNull.Value ? (double)reader["Longitude"] : 0;
                    v.Latitude = reader["Latitude"] != DBNull.Value ? (double)reader["Latitude"] : 0;
                    v.RoleType = (RoleType )(int)reader["Role"];
                    v.MaximumDistance = reader["MaxDistance"] != DBNull.Value ? Convert.ToDouble(reader["MaxDistance"]) : 0;
                    v.distance_Type = reader["DistanceType"] != DBNull.Value? (Distance_type)Convert.ToInt32(reader["DistanceType"]): (Distance_type)0;
                }
                conn.Close();
                return v;
            }
            catch (Exception)
            {
                return null;
            }
        }
        //חיפוש מתנדב לפי שם
        public Volunteer Authenticate(Volunteer v)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand();
            command.Connection = conn;
            command.CommandText = $"SELECT * FROM Users WHERE FullName LIKE '%{v.FullName}%' and password="+v.Password;

           // List<Volunteer> volunteers = new List<Volunteer>();

            try
            {
                conn.Open();
                //אוביקט המצביע לתחילת הנתונים ששלפתי
                SqlDataReader reader = command.ExecuteReader();
                //בדיקה כמה נתונים נשלפו
                if (!reader.HasRows)
                    return null;
                Volunteer vol = new Volunteer();
                while (reader.Read())
                {
                    // Volunteer v = new Volunteer();
                    vol.IdVolunteer = (int)reader["VolunteerID"];
                    vol.FullName = reader["FullName"].ToString();
                    vol.IdentityNumber = reader["IDNumber"].ToString();
                    vol.PhoneNumber = reader["Phone"].ToString();
                    vol.Email = reader["Email"].ToString();
                    vol.Password = reader["Password"].ToString();
                    vol.Adress = reader["Address"].ToString();
                    vol.Longitude = reader["Longitude"] !=null? (double)reader["Longitude"] : 0;
                    vol.Latitude = reader["Latitude"] != null? (double)reader["Latitude"] : 0;
                    vol.RoleType = reader["Role"].ToString()=="FALSE"?RoleType.Volunteer : RoleType.Manager;
                    vol.MaximumDistance = reader["MaxDistance"] != DBNull.Value ? Convert.ToDouble(reader["MaxDistance"]) : 0;
                    vol.distance_Type = reader["DistanceType"] != DBNull.Value ? (Distance_type)Convert.ToInt32(reader["DistanceType"]) : (Distance_type)0;

                    return vol;
                }
                command.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception e)
            {
                return null; // במקרה של שגיאה מחזירים רשימה ריקה
            }

            return null;
        }


    }
}
