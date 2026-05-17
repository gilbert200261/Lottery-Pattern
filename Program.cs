   using System;
   using System.Collections.Generic;
   using System.IO;
   using System.Text.Json;

   namespace LotteryPatternApp
   {
       public class LotteryDraw
       {
           public int DrawId { get; set; }
           public string DrawDate { get; set; } = string.Empty;
           public string WinningNumbers { get; set; } = string.Empty;
           public string Shift { get; set; } = string.Empty;
           public int NumSum { get; set; }
       }

       class Program
       {
           static void Main(string[] args)
           {
               string filePath = "lottery_data.json";

               if (!File.Exists(filePath))
               {
                   Console.WriteLine($"Error: File '{filePath}' missing.");
                   return;
               }

               try
               {
                   string jsonString = File.ReadAllText(filePath);
                   List<LotteryDraw>? draws = JsonSerializer.Deserialize<List<LotteryDraw>>(jsonString);

                   if (draws != null && draws.Count > 0)
                   {
                       int eveningCount = 0;
                       int middayCount = 0;
                       int totalSum = 0;

                       Console.WriteLine("--- HISTORICAL DRAW RECORDS ---\n");

                       foreach (var draw in draws)
                       {
                           if (draw.Shift == "Evening")
                           {
                               Console.ForegroundColor = ConsoleColor.Cyan;
                               eveningCount++;
                           }
                           else
                           {
                               Console.ForegroundColor = ConsoleColor.Yellow;
                               middayCount++;
                           }

                           Console.WriteLine($"Draw #{draw.DrawId} | Date: {draw.DrawDate} | [{draw.Shift}]");
                           Console.ResetColor();
                           Console.WriteLine($"  Winning Numbers: {draw.WinningNumbers}");
                           Console.WriteLine($"  Digit Sum:       {draw.NumSum}");
                           Console.WriteLine(new string('-', 40));

                           totalSum += draw.NumSum;
                       }

                       double averageSum = (double)totalSum / draws.Count;
                       Console.WriteLine($"\nTotal Analyzed: {draws.Count} | Evening: {eveningCount} | Midday: {middayCount} | Avg Sum: {averageSum:F2}");
                   }
               }
               catch (Exception ex)
               {
                   Console.WriteLine($"An error occurred: {ex.Message}");
               }

               Console.WriteLine("\nPress any key to exit...");
               Console.ReadKey();
           }
       }
   }
