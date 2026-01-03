using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance2.logic
{
    public class Person
    {
        public string firstname;
        public string lastname;
    }
    public class Employee : Person
    {
        public int id;
    }
  
}
