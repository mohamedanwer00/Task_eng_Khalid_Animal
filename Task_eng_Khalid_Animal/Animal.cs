using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_eng_Khalid_Animal
{
    internal abstract class Animal: IFeedable
    {
        public string Name { get; set; }
        public int Age { get; set; }
        
        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public abstract void MakeSound();
        public virtual void DisplayInfo()
        {
            Console.Write($"Animal:  Name: {Name}, Age: {Age},");
        }
        public abstract void Feed();


    }
}
