public class Program
{
    public static void Main(string[] args)
    {
        Dog myDog = new Dog();

        myDog.fullName = "Thunder";
        myDog.age = 4;
        myDog.race = "Labrador";

       // myDog.AgeVerification();
        myDog.ShowDogInfo();

        Console.ReadLine();
    }
}