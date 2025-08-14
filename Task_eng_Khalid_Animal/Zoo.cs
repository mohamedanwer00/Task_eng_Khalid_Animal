using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_eng_Khalid_Animal
{
    internal class Zoo
    {
        public string Name { get; set; }
        public Animal[] animals;
        public Zoo(string zooName, int capacity)
        {
            Name = zooName;
            animals = new Animal[capacity];
        }

        public void AddAnimal(Animal animal)
        {
            for (int i = 0; i < animals.Length; i++)
            {
                if (animals[i] == null)
                {
                    animals[i] = animal;
                    Console.WriteLine($"{animal.Name} has been added to the zoo.");
                    return;
                }
            }
            Console.WriteLine("Zoo is at full capacity, cannot add more animals.");
        }
        public void ShowAllAnimals()
        {
            Console.WriteLine($"Animals in {Name}:");
            foreach (var animal in animals)
            {
                if (animal != null)
                {
                    animal.DisplayInfo();
                    Console.WriteLine();
                }
            }
        }
    }
}
