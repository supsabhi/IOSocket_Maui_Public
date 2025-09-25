using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace IoSocketDemo.Models
{
    public class ParkingMessage
    {
        public string Var1 { get; set; }
        public string Var2 { get; set; }
        public string Var3 { get; set; }

        public ParkingMessage(string var1, string var2, string var3)
        {
            Var1 = var1;
            Var2 = var2;
            Var3 = var3;
        }
    }





}
