using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int No_of_participant;

        Console.Write("Enter number of participant: ");
        No_of_participant = Convert.ToInt32(Console.ReadLine());

        string[] participant = new string[No_of_participant];

        for (int i = 0; i < No_of_participant; i++)
        {
            Console.Write("Enter your name (Participant {0}): ", (i + 1));
            participant[i] = Console.ReadLine();
            Console.WriteLine("Name: " + participant[i] + " Your Serial No is: " + (i + 1));
        }

        // Copy original list for result shuffling
        string[] res_participant = new string[No_of_participant];
        Array.Copy(participant, res_participant, No_of_participant);

        // Shuffle the result list
        Random res = new Random();
        for (int i = 0; i < No_of_participant; i++)
        {
            int randIndex = res.Next(i, No_of_participant);
            string temp = res_participant[i];
            res_participant[i] = res_participant[randIndex];
            res_participant[randIndex] = temp;
        }

        Console.WriteLine("\n=== Result List ===");
        for (int i = 0; i < No_of_participant; i++)
        {
            Console.WriteLine("Serial " + (i + 1) + ": Name: " + res_participant[i]);
        }
    }
}
