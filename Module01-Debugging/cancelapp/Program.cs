using System;
using System.Threading;
using System.Threading.Tasks;

namespace cancelapp
{
    class Program
    {
        static readonly ManualResetEvent waitEvent = new ManualResetEvent(false);

        static void Loop(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId} tick");
                    Thread.Sleep(300);
                }
            }
            finally
            {
                waitEvent.Set();
            }
        }

        static void Main(string[] args)
        {
            Person p = new() { Name = "Adi", Age = 4, HasName = true };

            Console.ReadLine();

            CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            Task.Run(() => Loop(cts.Token));

            waitEvent.WaitOne();
        }
    }

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public bool HasName { get; set; }
    }
}
