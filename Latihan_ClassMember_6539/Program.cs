using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass_6539
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Membuat objek
            PlaneTicket ticket1 = new PlaneTicket();
            PlaneTicket ticket2 = new PlaneTicket();

            // Mengisi data untuk ticket1
            ticket1.Origin = "JOGJA";
            ticket1.Destination = "PKU";
            ticket1.Cost = 100;
            ticket1.Currency = "1500000";

            // Mengisi data untuk ticket2
            ticket2.Origin = "JKT";
            ticket2.Destination = "PKU";
            ticket2.Cost = 750000;
            ticket2.Currency = "50";

            // Menampilkan informasi tiket
            Console.WriteLine("Origin: {0}", ticket1.Origin);
            Console.WriteLine("Destination: {0}", ticket1.Destination);
            Console.WriteLine("Cost: {0} (USD)", ticket1.Cost);
            Console.WriteLine("Convert to Rupiah: {0}\n", ticket1.Currency);

            Console.WriteLine("Origin: {0}", ticket2.Origin);
            Console.WriteLine("Destination: {0}", ticket2.Destination);
            Console.WriteLine("Cost: {0} (IDR)", ticket2.Cost);
            Console.WriteLine("Convert to Dolar: {0}", ticket2.Currency);

        }

    }
}