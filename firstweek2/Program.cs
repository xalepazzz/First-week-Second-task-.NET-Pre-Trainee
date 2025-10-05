using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace firstweek2
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            DateTime time = DateTime.Now;
            Console.WriteLine($"Работа обычного метода началась");
            for (int i = 1; i < 4; i++)
            {
                AsyncWork.ProcessData($"Файл{i}");
            }
            Console.WriteLine($"Работа обычного метода закончилась за {(DateTime.Now - time).Seconds} секунды");


            List<Task> tasks = new List<Task>();
            time = DateTime.Now;
            Console.WriteLine($"Работа асинхронных методов началась");
            for (int i = 1; i < 4; i++)
            {
                tasks.Add(AsyncWork.ProcessDataAsync($"Async файл{i}"));
            }

            await Task.WhenAll(tasks);

            Console.WriteLine($"Работа асинхронных методов закончилась за {(DateTime.Now - time).Seconds} секунды");
        }
    }
}
