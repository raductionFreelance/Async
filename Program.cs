using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;


namespace Multithread
{
    class Program
    {
        static async Task Main()
        {
            //1
            Task task = Task.Run(() =>
            {
                Console.WriteLine("Task is running...");
                for (int i = 0; i < 51; i++) { 
                    Console.WriteLine(i.ToString());
                }
                Console.WriteLine("Task completed.");
            });
            await task;

            //2
            Console.WriteLine("Enter begining: ");
            int begining = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter ending: ");
            int ending = int.Parse(Console.ReadLine());

            task = Task.Run(() =>
            {
                Console.WriteLine("Task is running...");
                for (int i=begining; i < ending; i++)
                {
                    Console.WriteLine(i.ToString());
                }
                Console.WriteLine("Task completed.");
            });
            await task;

            //3
            Console.WriteLine("Enter begining: ");
            int begining1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter ending: ");
            int ending1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter how many threads: ");
            int threadCount = int.Parse(Console.ReadLine());

            int nums = ending1 - begining1 + 1;
            int step = nums / threadCount;

            List<Task> tasks = new List<Task>();

            for(int i = 0; i < threadCount; i++)
            {
                int start = begining1 + i * step;
                int end = (i == threadCount - 1) ? ending1 : start + step - 1;

                int threadId = i + 1;

                Task t = Task.Run(() =>
                {
                    Console.WriteLine($"Task {threadId} is running...");
                    for (int j = start; j <= end; j++)
                    {
                        Console.WriteLine(j.ToString());
                    }
                    Console.WriteLine($"Task {Task.CurrentId} completed.");
                });
                tasks.Add(t);
            }
            await Task.WhenAll(tasks);

            //4
            List<int> numbers = new List<int>();
            for(int i = 1; i <= 10000; i++)
            {
                Random rand = new Random(); 
                int randomNumber = rand.Next();
            }

            Task<int> maxValue = Task.Run(() =>
             {
                 Console.WriteLine("Finding max value...");
                 int max = numbers.Max();
                 Console.WriteLine($"Max value: {max}");
                 return max;
             });

            int maxValueResult = await maxValue;


            Task<int> minValue = Task.Run(() =>
            {
                Console.WriteLine("Finding min value...");
                int min = numbers.Min();
                Console.WriteLine($"Min value: {min}");
                return min;
            });

            int minValueResult = await minValue;


            Task<double> AVG = Task.Run(() =>
            {
                Console.WriteLine("Finding AVG value...");
                double avg = numbers.Average();
                Console.WriteLine($"Max value: {avg}");
                return avg;
            });

            double avg = await AVG;

            //5

            var dataToSave = new
            {
                numbers = numbers,
                maxValue = maxValueResult,
                minValue = minValueResult,
                AVG = avg
            };
            
            var options = new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonData = System.Text.Json.JsonSerializer.Serialize(dataToSave, options);

            File.WriteAllText("results.json", jsonData);
        }
    }
}

