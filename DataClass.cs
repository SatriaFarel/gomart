using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gomart
{
    public class ClassData
    {
        public static int id { get; set; }
        public static int position { get; set; }

        public static List<product> products = new List<product>();
    }

    public class product
    {
        public string id { get; set; }
        public int qty { get; set; }
        public int subtotal { get; set; }
    }
}
