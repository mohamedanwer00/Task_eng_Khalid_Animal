using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_eng_Khalid_Animal
{
    internal class Cat: Animal
    {
        // Properties specific to Cat class
        public string Color { get; set; }
        
        // Constructor for Cat class
        public Cat(string name, int age, string color) : base(name, age)
        {
            Color = color;
        }
        
        // Overriding the abstract method from Animal class
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} Say : Meow! Meow!");
        }
        
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Color: {Color}");
        }
        
        public override void Feed()
        {
            Console.WriteLine($"{Name} is being fed.");
        }

    }
}
