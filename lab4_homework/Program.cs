using System;

class Program
{
    static void Main()
    {
        string[] items = { "sword", "shield", "potion", "sword", "potion", "potion" };
        foreach (var item in items)
            Console.Write(item + " ");
        Console.WriteLine();

        int[] scores = { 10, 20, 15, 30, 25 };
        int totalScore = 0;
        foreach (int score in scores)
            totalScore += score;
        Console.WriteLine(totalScore);

        int[] numbers = { 1, 3, 7, 2, 5 };
        int max = numbers[0];
        foreach (int num in numbers)
            if (num > max) max = num;
        Console.WriteLine(max);

        int evenCount = 0, oddCount = 0;
        foreach (int num in numbers)
        {
            if (num % 2 == 0) evenCount++;
            else oddCount++;
        }
        Console.WriteLine($"{evenCount} {oddCount}");

        int[] times = { 120, 95, 110, 105, 100 };
        int minTime = times[0];
        foreach (int time in times)
            if (time < minTime) minTime = time;
        Console.WriteLine(minTime);

        string[] results = { "win", "loss", "win", "win", "loss" };
        int wins = 0, losses = 0;
        foreach (string result in results)
        {
            if (result == "win") wins++;
            else if (result == "loss") losses++;
        }
        Console.WriteLine($"{wins} {losses}");

        int[] gameScores = { 15, 20, 25, 30, 10 };
        int sum = 0;
        foreach (int score in gameScores)
            sum += score;
        double average = (double)sum / gameScores.Length;
        Console.WriteLine(average);

        string[] geraltInventory = { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
        for (int i = 0; i < geraltInventory.Length; i++)
            if (geraltInventory[i] == "Ласточка")
                geraltInventory[i] = "Кошка";
        foreach (string item in geraltInventory)
            Console.WriteLine(item);

        string[] companions = { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
        string[] roles = { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
        for (int i = 0; i < companions.Length; i++)
            Console.WriteLine($"{roles[i]}: {companions[i]}");
    }
}
