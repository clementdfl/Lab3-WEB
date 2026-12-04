using System;

namespace Lab3Topic3 {
    internal class program {
        private string fullName;
        private string necklace;
        private string race;
        public int age;
        

        public string fullName
        {
            get =>_fullName;
            set =>_fullName = value;
        }
          public string fullName
        {
            get =>necklace;
            set =>necklace = value;
        }
          public string race
        {
            get =>_race;
            set =>_race = value;
        }
          public string age
        {
            get =>_age;
            set =>_age = value;
        }

        public Person(string nom, string email, int birthYear)
        {
            fullName = name;
            neckplace = neckplace;
            age = age;
            race = race;
        }

        public void ShowDogInfo()
        {
            Console.WriteLine("Full Name: "+ fullName);
            Console.WriteLine("Age: "+age);
            Console.WriteLine("Race: "+race);
        }   
        public void AgeVerification()
        {
            if (age > 2)
            {
                Console.WriteLine("This dog is not a puppy.");
            }
        }
        public void Barking()
        {
            Console.WriteLine("Whoof !!");
        }
    }
}