
using System;

namespace Lab3Topic3
{
    public class Dog
    {
        // Attributs privés
        private string _fullName;
        private string _necklace;
        private string _race;
        private int _age;

        // Propriétés publiques
        public string FullName
        {
            get => _fullName;
            set => _fullName = value;
        }

        public string Necklace
        {
            get => _necklace;
            set => _necklace = value;
        }

        public string Race
        {
            get => _race;
            set => _race = value;
        }

        public int Age
        {
            get => _age;
            set => _age = value;
        }

        // Constructeur
        public Dog(string fullName, string necklace, string race, int age)
        {
            _fullName = fullName;
            _necklace = necklace;
            _race = race;
            _age = age;
        }

        public void ShowDogInfo()
        {
            Console.WriteLine("Full Name: " + FullName);
            Console.WriteLine("Necklace: " + Necklace);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Race: " + Race);
        }

        public void AgeVerification()
        {
            if (Age > 2)
            {
                Console.WriteLine("This dog is not a puppy.");
            }
            else
            {
                Console.WriteLine("This dog is a puppy.");
            }
        }

        public void Barking()
        {
            Console.WriteLine("Whoof !!");
        }
    }
}
