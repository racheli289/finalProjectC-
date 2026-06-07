using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class CategoryDTO
    {
        public static int nextId = 1;
        public int IdCategory { get; set; }
        public ReadingTypeDTO readingType { get; set; }//סוג הקריאה
    }
}
