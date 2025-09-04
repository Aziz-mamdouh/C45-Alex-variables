using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstTry
{
    internal class Manager
    {

        public string name;
        public int id;
        public int age;
        public int salary;



        public override string ToString()
        {
            return $" id = {id} , name : {name} , age = {age} , salary = {salary}" ;
        }

        public override bool Equals(object obj)
        {
            Manager other = obj as Manager;
            if (other == null) 
                return false;
            return this.name == other.name && this.id == other.id && this.age == other.age && this.salary == other.salary;
        }

        public override int GetHashCode() { 
            int hash = 17;
            hash= hash * 23 + name.GetHashCode();
            hash = hash * 23 + (name == null ? 0 : name.GetHashCode());
            return hash;

        
        
        }
    }
}
