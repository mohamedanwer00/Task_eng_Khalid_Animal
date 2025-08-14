namespace Task_eng_Khalid_Animal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zoo myZoo = new Zoo("Geza Zoo", 5);
            Dog dog1 = new Dog("Dog ", 5, "Bulldog");
            Cat cat1 = new Cat("Cat ", 3, "yellow");

            //Dog dog2 = new Dog("Dog2", 4, "Labrador");
            //Cat cat2 = new Cat("Cat2", 2, "black");
            //Dog dog3 = new Dog("Dog3", 6, "Beagle");
            //Cat cat3 = new Cat("Cat3", 1, "white");// This cat will not be added since the zoo is at full capacity
            myZoo.AddAnimal(dog1);
            myZoo.AddAnimal(cat1);
            //myZoo.AddAnimal(dog2);
            //myZoo.AddAnimal(cat2);
            //myZoo.AddAnimal(dog3);
            //myZoo.AddAnimal(cat3); // This will not be added since the zoo is at full capacity

            myZoo.ShowAllAnimals();

            dog1.Play();
            dog1.Play("frisbee");

        }
    }
}
