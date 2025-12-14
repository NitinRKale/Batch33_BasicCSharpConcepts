using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class DataTypeDemo
    {
        int? a;
        float f1 = 20.35f;
        decimal d1 = 20.20m;

        Int16 a1;
        Int32 a2; //8mb
        UInt64 a3;

        short a4=111;
        ushort a5=989;
        char a6 = 'a';
        bool a7=true;
        DateTime dt = DateTime.Now;
        Nullable<int> a8;

         // 'a'


        /// ValueType--> int,float, char,double,decimal,date,bool
        /// Reference Type--> class object and string
       

    }
}
