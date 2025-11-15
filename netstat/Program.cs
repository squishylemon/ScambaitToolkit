using System;
using System.Collections.Generic;
using System.Threading;
using System.Net;
using System.Net.Sockets;

namespace netstat
{
    class Program
    {
        static string GetLocalLAN()
        {
            string result = "192.168.1.100";
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    result = ip.ToString();
                }
            }
            return result;
        }

        static void Main(string[] args)
        {
            var rand = new Random();
            int count = rand.Next(25, 75);
            string lan = GetLocalLAN();

            Console.WriteLine();
            Console.WriteLine("Active Connections");
            Console.WriteLine();
            Console.WriteLine("  Proto          Local Address           Foreign Address         State");
            Console.WriteLine();

            var entries = new List<string>();

            for (int i = 0; i < count; i++)
            {
                string proto = rand.Next(0, 2) == 0 ? "TCP" : "UDP";
                string localIp = lan + ":" + rand.Next(40000, 60000);
                string foreignIp = rand.Next(10, 255) + "." + rand.Next(0, 255) + "." + rand.Next(0, 255) + "." + rand.Next(0, 255) + ":" + rand.Next(40, 9000);

                string state;
                if (proto == "UDP")
                {
                    state = "LISTENING";
                }
                else
                {
                    int r = rand.Next(0, 3);
                    if (r == 0) state = "ESTABLISHED";
                    else if (r == 1) state = "TIME_WAIT";
                    else state = "CLOSE_WAIT";
                }

                string line = "  " + proto.PadRight(6) + "       " + localIp.PadRight(22) + " " + foreignIp.PadRight(22) + " " + state;
                entries.Add(line);
                Console.WriteLine(line);
                Thread.Sleep(250);
            }

            Console.WriteLine();
            Thread.Sleep(2500);
            Console.WriteLine("Securing system, please wait...");
            Thread.Sleep(1000);

            int total = entries.Count;

            for (int i = 0; i < total; i++)
            {
                int width = 100;
                int progress = (i + 1) * width / total;

                Console.Write("[");
                Console.Write(new string('#', progress));
                Console.Write(new string('-', width - progress));
                Console.Write("] " + ((i + 1) * 100 / total) + "%");
                Console.SetCursorPosition(0, Console.CursorTop);
                Thread.Sleep(rand.Next(80, 160));
            }

            Thread.Sleep(500);
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine("No foreign addresses found. Computer is secure from hackers!");
            Console.WriteLine();

#if DEBUG
            Console.ReadLine();
#endif
        }
    }
}
