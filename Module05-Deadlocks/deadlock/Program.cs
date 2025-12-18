using System;
using System.Threading;
using System.Threading.Tasks;

namespace deadlock
{
    class Program
    {
        private static readonly object Lck1 = new object();
        private static readonly Mutex Lck2 = new Mutex();

        static async Task Main(string[] args)
        {
            Task t1 = Task.Run(Lock1);
            Task t2 = Task.Run(Lock2);

            await Task.WhenAny(t1, t2);
        }

        static void Lock1() {
            lock (Lck1) {
                Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(1000);
                Lck2.WaitOne();
                Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} - locked");
            }
        }

        static void Lock2() {
            Lck2.WaitOne();
            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(1000);
            lock (Lck1) {
                Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} - locked");
            }
        }
    }
}
