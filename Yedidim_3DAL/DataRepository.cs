using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YZ_Entities;
using YZ_Warehouse;

namespace Yedidim_3DAL
{
    public class DataRepository
    {
        // =======================
        // קריאות (Call)
        // =======================

        // הוספת קריאה
        public void AddCall(Call call)
        {
            call.IdCall = configuration.GetNextCallId(); // נותן ID ייחודי לקריאה
            DataLists.Calls.Add(call.IdCall, call);      // מוסיף למאגר הקריאות
        }

        // שליפה לפי ID
        public Call GetCallById(int id)
        {
            if (DataLists.Calls.ContainsKey(id))
                return DataLists.Calls[id];
            return null; // אם לא נמצא
        }

        // החזרת כל הקריאות
        public List<Call> GetCalls()
        {
            return DataLists.Calls.Values.ToList();
        }

        // מחיקת קריאה
        public bool DeleteCall(int id)
        {
            return DataLists.Calls.Remove(id);
        }

        // =======================
        // מתנדבים (Volunteer)
        // =======================

        // הוספת מתנדב
        public void AddVolunteer(Volunteer v)
        {
            v.IdVolunteer = configuration.GetNextVolunteerId(); // נותן ID ייחודי למתנדב
            DataLists.Volunteers.Add(v.IdVolunteer, v);         // מוסיף למאגר המתנדבים
        }

        // שליפה לפי ID
        public Volunteer GetVolunteerById(int id)
        {
            if (DataLists.Volunteers.ContainsKey(id))
                return DataLists.Volunteers[id];
            return null;
        }

        // החזרת כל המתנדבים
        public List<Volunteer> GetVolunteers()
        {
            return DataLists.Volunteers.Values.ToList();
        }

        // מחיקת מתנדב
        public bool DeleteVolunteer(int id)
        {
            return DataLists.Volunteers.Remove(id);
        }

        // =======================
        // קטגוריות (Category)
        // =======================

        // הוספת קטגוריה
        public void AddCategory(Category category)
        {
            category.IdCategory = configuration.GetNextCategoryId(); // נותן ID ייחודי לקטגוריה
            DataLists.Categories.Add(category.IdCategory, category); // מוסיף למאגר הקטגוריות
        }

        // שליפה לפי ID
        public Category GetCategoryById(int id)
        {
            if (DataLists.Categories.ContainsKey(id))
                return DataLists.Categories[id];
            return null;
        }

        // החזרת כל הקטגוריות
        public List<Category> GetCategories()
        {
            return DataLists.Categories.Values.ToList();
        }

        // מחיקת קטגוריה
        public bool DeleteCategory(int id)
        {
            return DataLists.Categories.Remove(id);
        }

        // =======================
        // חיפושים בסיסיים (אופציונלי)
        // =======================

        // חיפוש מתנדבים לפי שם
        public List<Volunteer> SearchVolunteersByName(string name)
        {
            return DataLists.Volunteers.Values
                .Where(v => v.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // חיפוש קריאות לפי כתובת (דוגמה: עיר)
        public List<Call> SearchCallsByAddress(string addressPart)
        {
            return DataLists.Calls.Values
                .Where(c => c.AdressCall.Contains(addressPart, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
 }
