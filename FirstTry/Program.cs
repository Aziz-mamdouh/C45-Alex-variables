using System;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FirstTry
{
    internal class Program
    {
        private static object console;

        static void Main(string[] args)
        {
            //1- Create variables for all types (15 types) that exist in the Presentation.
            //Add comments to explain if the type is value or reference type and how
            //many bytes each takes.
            byte b = 250;         //value type 1 byte
            sbyte sb = -100;      //value type 1 byte
            short s = 1222;       //value type 2 byte
            ushort us = 1224;     //value type 2 byte
            int num = 16685;      //value type 4 byte
            uint unum = 15748;    //value type 4 byte
            long l = 64567;       //value type 8 byte
            ulong ul = 26896446;   //value type 8 byte
            float f = 0.0657f;      //value type 4 byte
            double d = 1.6547d;       //value type 8 byte
            decimal de = 6.7678638m;    //value type 16 byte
            char c = 'A';                //value type 2 byte
            string name = "Aziz";       // reference type
            bool gender = true;        //value type 1 byte


            //Q2 Give an example and explain what is stored in each part of memory
            //(code, method area, static area, stack, heap).
            //code : machine code
            //method area : methods ,type info
            //static area : statics field , constant
            //stack : variable field , refrences to heap objects
            //heap : object ,string , array


            //Q4 create 3 objects, add data to all, and print them. 
            Manager m1 = new Manager();
            Manager m2 = new Manager();
            Manager m3 = new Manager();

            m1.name = "Ahmed";
            m1.id = 1122;
            m1.age = 22;
            m1.salary = 12000;

            m2.name = "Aziz";
            m2.id = 1123;
            m2.age = 22;
            m2.salary = 12500;

            m3.name = "Mark";
            m3.id = 1124;
            m3.age = 21;
            m3.salary = 13000;

            Console.WriteLine("Manager Name:" + m1.name + " Id:" +m1.id+ " Age:"+m1.age +" salary: "+ m1.salary);
            Console.WriteLine("Manager Name:" + m2.name + " Id:" + m2.id + " Age:" + m2.age + " salary: " + m2.salary);
            Console.WriteLine("Manager Name:" + m3.name + " Id:" + m3.id + " Age:" + m3.age + " salary: " + m3.salary);


            //Q5 - Give an example to explain how the internal pool works.
            string name1 = "Aziz";
            string name2 = "Aziz";
            //the refrence type of name1 = refrence type of name2  
            // because interpool check in heap if valie "Aziz" exist take name2 same address in stack 


            //Q6- Give 2 codes to explain immutable vs mutable.
            //mutable : can be change
            int num1 = 5;
            num1++;
            Console.WriteLine(num1);       //num1=6

            //immutable : can't be change
            string namee = "Aziz";
            string newName = namee + " Mamdouh";
            Console.WriteLine(namee);     
            Console.WriteLine(newName);

            //Q7- String is immutable but you can change the value. Explain how it works
            //in terms of memory.Give the steps and draw the stack and heap after
            //each step.
            string fullName = "Aziz Mamdouh";   //store "Aziz .." in heap and fullname in stack  
            fullName ="Ahmed Khaled";        //sting immutable but create new obj in heap "ahmed.." and update reference in stack
            Console.WriteLine(fullName);      //"Ahmed khaled"   


            //Q9 Prove that Object is the parent of all types in C#.
            object obj1 = 155;
            object obj2 = "Omar";
            Console.WriteLine(obj1.GetType());
            Console.WriteLine(obj2.GetType());

            //Q 9- Create a simple function that takes object as a parameter, then call the
            //function with different types.
            printParameter(1256);
            printParameter("mission done");

            //Q10- Create a simple function that takes a generic as a parameter, then call
            //the function with different types.Explain why this is better than using
            //object.
            printGenetric(754);
            printGenetric("hodaaaa");
            //why this is better ? because it isn't need to boxing

            //Q12- Override ToString method in the Manager class to print all the fields.
            //Then run the code to ensure it works.
            Manager manager = new Manager();
            manager.id = 21010821;
            manager.name = "Aziz Mamdouh";
            manager.age = 22;
            manager.salary = 70000;
            Console.WriteLine(manager.ToString());

            //Q13 Explain the difference between using Equals and ==.
            // equals : method in object compare between values in value type and between references
            // == : operation compare like equals


            //Q14 Explain why Equals returns false when comparing 2 objects.
            //may because have diff reference (Address)

            //Q15- Override Equals in the Manager class to return true if the two objects
            //are identical(same 4 field values).
            Manager m11 = new Manager();
            m11.id = 21010821;
            m11.name = "Aziz Mamdouh";
            m11.age = 22;
            m11.salary = 70000;

            Manager m12 = new Manager();
            m12.id = 21010821;
            m12.name = "Aziz Mamdouh";
            m12.age = 22;
            m12.salary = 70000;

            Console.WriteLine(m11.Equals(m12));

            //16- Explain what encryption and hashing are and the differences between
            //them.
            // encryption :A way to convert data into a secret form so no one can read it without a key
            // Hashing :A way to create a fixed-length unique code from the data

            //17 - Explain what GetHashCode does and why we need it while Equals
            //exists.
            //it is fast filter 

            //18 - Override GetHashCode in the Manager class, and explain the
            //overridden code with comments.
            //in manager class
        }


        //Q 9- Create a simple function that takes object as a parameter, then call the
        //function with different types.
        static void printParameter(object value )
        {
            Console.WriteLine($"the value = { value}");
        }

        //10- Create a simple function that takes a generic as a parameter, then call
        //the function with different types.Explain why this is better than using
        //object.

        static void printGenetric<x>(x value) {
            Console.WriteLine(value);
        
        }
    }

}
