namespace OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part01
            // Q1:
            // Static Binding:
            // happens at compile time
            // the method to call is decided before the program runs
            // Example: method overloading

            // Dynamic Binding:
            // happens at runtime
            // the method to call is decided while the program is running.
            // Example: method overriding 


            // Q2:
            // Method Overloading:
            // same method name, different parameters 
            // happens in the same class
            // compile-time polymorphism

            // Method Overriding:
            // redefining a method in child class
            // must have same signature
            // requires inheritance
            // runtime polymorphism


            // Q3:
            // virtual  → allows a method to be overridden in a child class
            // override → used in child class to override a virtual method
            // sealed   → prevents further overriding
            // base     → calls the parent class version of the method
            #endregion
            #region part02
            Cinema cinema = new Cinema("Galaxy");
            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception", 150, "A-5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

            Console.WriteLine("\n=========== SetPice Test ===========");
            t1.SetPrice(150);
            Console.WriteLine("Setting price directly: 150");

            t1.SetPrice(100, 1.5m);
            Console.WriteLine("Setting price with multiplier: 100 x 1.5 = 150");

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();
            Cinema.ProcessTicket(t2);

            cinema.CloseCinema();
            #endregion
        }
    }
}
