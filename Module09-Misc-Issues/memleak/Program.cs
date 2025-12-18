using Microsoft.Diagnostics.Runtime;
using System;
using System.Linq;

namespace memleak
{
    class Program
    {
        static void Main(string[] args)
        {
            int pid = int.Parse(args[0]);

            while (true)
            {
                EnumRegions(pid);

                GC.Collect();

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
        private static void EnumRegions(int pid)
        {
            using DataTarget target = DataTarget.CreateSnapshotAndAttach(pid);

            foreach (ClrInfo clrVersion in target.ClrVersions)
            {
                using ClrRuntime runtime = clrVersion.CreateRuntime();

                TouchOtherRegions(runtime);
            }
        }

        private static void TouchOtherRegions(ClrRuntime runtime)
        {
            ClrHeap heap = runtime.Heap;
            heap.EnumerateRoots().Count();
        }
    }
}
