using System.Diagnostics;

namespace es1._13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Thread t1 = new Thread(() =>
            {
                Thread.Sleep(3000);
            });
            Thread t2 = new Thread(() =>
            {
                Thread.Sleep(4000);
            });
            Thread t3 = new Thread(() =>
            {
                Thread.Sleep(5000);
            });
            t1.Start();
            t2.Start();
            t3.Start();
            t1.Join();
            t2.Join();
            t3.Join();
            sw.Stop();
            Console.WriteLine($"Per fare tutto ci ho messo {sw.ElapsedMilliseconds} secondi");
        }
    }
}