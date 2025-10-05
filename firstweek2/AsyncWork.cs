using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace firstweek2
{
    public static class AsyncWork
    {
        public static void ProcessData(string dateName)
        {

            Console.WriteLine($"Работа c {dateName} началась");
            Thread.Sleep(3000);
            Console.WriteLine($"Работа c {dateName} закончилась");
        }

        public static async Task ProcessDataAsync(string dateName)
        {
            DateTime time = DateTime.Now;
            Console.WriteLine($"Работа c {dateName} началась");
            await Task.Delay(3000);
            Console.WriteLine($"Работа c {dateName} закончилась");
        }
    }
}
