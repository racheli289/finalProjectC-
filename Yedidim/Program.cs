using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yedidim_1Ul
{
    internal class Program
    {
        //הוספת מתנדב
        static async Task AddVolunteer()
        {
            var volunteerBL = new VolunteerBL();

            Console.WriteLine("Enter volunteer full name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter ID number:");
            string id = Console.ReadLine();

            Console.WriteLine("Enter phone number:");
            string phone = Console.ReadLine();

            Console.WriteLine("Enter email:");
            string email = Console.ReadLine();

            Console.WriteLine("Enter address:");
            string address = Console.ReadLine();

            Volunteer vol = new Volunteer
            {
                FullName = name,
                IdentityNumber = id,
                PhoneNumber = phone,
                Email = email,
                Adress = address
            };

            bool success = await volunteerBL.AddVolunteer(vol);
            Console.WriteLine(success ? "Volunteer added successfully!" : "Failed to add volunteer.");
        }
        //הוספת קריאה
        static async Task AddCall()
        {
            var callBL = new CallBL(); 

            Console.WriteLine("Enter call title:");
            string title = Console.ReadLine();

            Console.WriteLine("Enter call description:");
            string description = Console.ReadLine();

            Console.WriteLine("Enter volunteer ID for this call:");
            string volunteerId = Console.ReadLine();

            Console.WriteLine("Enter category ID for this call:");
            string categoryId = Console.ReadLine();

            Call call = new Call
            {
                Title = title,
                Description = description,
                VolunteerID = volunteerId,
                CategoryID = categoryId
            };

            bool success = await callBL.AddCall(call);
            Console.WriteLine(success ? "Call added successfully!" : "Failed to add call.");
        }
        //הוספת קטגוריה
        static async Task AddCategory()
        {
            var categoryBL = new CategoryBL(); 

            Console.WriteLine("Enter category name:");
            string name = Console.ReadLine();

            Category category = new Category
            {
                CategoryName = name
            };

            bool success = await categoryBL.AddCategory(category);
            Console.WriteLine(success ? "Category added successfully!" : "Failed to add category.");
        }
}


        static async Task Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("בחר פעולה:");
                Console.WriteLine("1 - הוסף מתנדב");
                Console.WriteLine("2 - הוסף קריאה");
                Console.WriteLine("3 - הוסף קטגוריה");
                Console.WriteLine("0 - יציאה");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await AddVolunteer();
                        break;
                    case "2":
                        await AddCall();
                        break;
                    case "3":
                        await AddCategory();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("בחירה לא תקינה, נסה שוב.");
                        break;
                }

                Console.WriteLine();
            }
    }
}
