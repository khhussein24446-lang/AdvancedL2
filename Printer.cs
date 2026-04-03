namespace Printer
{
   
       

public interface IPrinter
        {
            void Print();
        }

        public class Report : IPrinter
        {
            public void Print()
            {
                Console.WriteLine("Printing Report...");
            }
        }

        public class Invoice : IPrinter
        {
            public void Print()
            {
                Console.WriteLine("Printing Invoice...");
            }
        }

        public class SimplePrinter<T> where T : IPrinter
        {
            public void PrintItem(T item)
            {
                item.Print();
            }
        }

        internal class Program
        {
            static void Main()
            {
                Report report = new Report();
                Invoice invoice = new Invoice();

                SimplePrinter<Report> printer1 = new SimplePrinter<Report>();
                printer1.PrintItem(report);

                SimplePrinter<Invoice> printer2 = new SimplePrinter<Invoice>();
                printer2.PrintItem(invoice);
            }
        }
    
}
