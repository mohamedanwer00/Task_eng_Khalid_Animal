using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_eng_Khalid_Animal
{
    internal class Dog: Animal
    {
        // Properties specific to Dog class
        public string Breed { get; set; }
        // Constructor for Dog class
        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }
        // Overriding the abstract method from Animal class
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} Say : Woof! Woof!");
        }
        public override void DisplayInfo()
        {
            //Console.WriteLine($"Dog info : Name : {Name} , Age : {Age} , Breed : {Breed}");
            base.DisplayInfo();
            Console.WriteLine($"Breed: {Breed}");
        }
        public override void Feed()
        {
            Console.WriteLine($"{Name} is being fed.");
        }
        // overloaded method
        public void Play()
        {
            Console.WriteLine($"{Name} is playing with a ball.");
        }
        // overloaded method with parameters
        public void Play(string toy)
        {
            Console.WriteLine($"{Name} is playing with a {toy}.");
        }

    }
}
