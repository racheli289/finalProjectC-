using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YZ_Entities
{
    public class Category
    {
        public static int nextId = 1;
        public  int IdCategory { get; set; }
        public ReadingType readingType { get; set; }//סוג הקריאה
        public Category() {
            IdCategory = configuration.NextCallId++ ;
        }
        public override string ToString()
        {
            return IdCategory.ToString();
        }

    }
}
