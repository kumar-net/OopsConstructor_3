using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace OopsConstructor_3
{
    internal class Employee
    { //Here we are declaring instance variables and we are not going to create any conctructor
        int eno;
        string ename;
        int esal;

        public void displayempinfo()
        {
            Console.WriteLine("emp no is:" + eno);
            Console.WriteLine("emp name is:" + ename);
            Console.WriteLine("salry is:" + esal);
        }

    }
}
