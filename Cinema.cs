using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{
    internal class Cinema
    {
        public string CinemaName { get; set; }

        private Ticket[] tickets = new Ticket[20];
        private Projector projector = new Projector();

        public Cinema(string name)
        {
            CinemaName = name;
        }

        public void OpenCinema()
        {
            Console.WriteLine("========= Cinema Opened =========");
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine("\n========= Cinema Closed =========");
            projector.Stop();
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    break;
                }
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========= All Tickets =========");

            foreach (var t in tickets)
            {
                if (t != null)
                {
                    t.PrintTicket();
                    Console.WriteLine();
                }

            }
        }

        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine("\n========= Process Single Ticket =========");
            t.PrintTicket();
        }
    }

}
