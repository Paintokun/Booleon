using System;

class CarInsurance
{
    static void Main()
    {
        // Question 1
        Console.WriteLine("What is your age?");
        string ageInput = Console.ReadLine();
        int age = int.Parse(ageInput);

        // Question 2
        Console.WriteLine("Have you ever had a DUI? (true/false)");
        string duiInput = Console.ReadLine();
        bool hadDui = duiInput.ToLower() == "true";

        // Question 3
        Console.WriteLine("How many speeding tickets do you have?");
        string ticketsInput = Console.ReadLine();
        int tickets = int.Parse(ticketsInput);

        // checking if over 15, no DUIs, 3 or fewer tickets
        bool qualified = (age > 15) && (!hadDui) && (tickets <= 3);

        Console.WriteLine("Qualified?");
        Console.WriteLine(qualified.ToString().ToLower());
    }
}
