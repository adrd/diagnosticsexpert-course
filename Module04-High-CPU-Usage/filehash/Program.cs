using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using LowLevelDesign.Hexify;

namespace filehash
{
    class Program
    {
        static void Main()
        {
            Console.Write("A path to a file: ");
            string path = Console.ReadLine();

            if (!File.Exists(path))
            {
                Console.WriteLine($"'{path}' does not point to a file");
            }
            else
            {
                foreach ((string hashName, byte[] hashValue) in ComputeHash(path))
                {
                    Console.WriteLine($"{hashName} = {Hex.ToHexString(hashValue)}");
                }
            }
        }

        public static (string hashName, byte[] hashValue)[] ComputeHash(string filePath)
        {
            Stopwatch sw = new Stopwatch();
            using FileStream stream = File.OpenRead(filePath);
            Random rnd = new Random();
            HashAlgorithm[] hashes = new HashAlgorithm[] { MD5.Create(), SHA1.Create(), SHA256.Create() };
            byte[] buffer = new byte[4096];

            long readFileTimeTicks = 0L;
            long hashTimeTicks = 0L;

            while (true)
            {
                sw.Restart();
                int bytesRead = stream.Read(buffer);
                readFileTimeTicks += sw.ElapsedTicks;

                if (bytesRead != buffer.Length)
                {
                    sw.Restart();
                    foreach (HashAlgorithm hash in hashes)
                    {
                        hash.TransformFinalBlock(buffer, 0, bytesRead);
                    }
                    hashTimeTicks += sw.ElapsedTicks;

                    Console.WriteLine($"Read file: {TimeSpan.FromTicks(readFileTimeTicks).TotalMilliseconds:0.00} ms");
                    Console.WriteLine($"Hash file: {TimeSpan.FromTicks(hashTimeTicks).TotalMilliseconds:0.00} ms");

                    return hashes.Select(h => (h.GetType().FullName, h.Hash)).ToArray();
                }
                sw.Restart();
                foreach (HashAlgorithm hash in hashes)
                {
                    hash.TransformBlock(buffer, 0, bytesRead, buffer, 0);
                }
                hashTimeTicks += sw.ElapsedTicks;
            }
        }
    }
}
