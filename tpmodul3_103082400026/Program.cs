using System;

namespace tpmodul3_103082400026
{
    public enum Kelurahan
    {
        Batununggal, Kujangsari, Mengger, Wates, Cijaura,
        Jatisari, Margasari, Sekejati, Kebonwaru, Maleer, Samoja
    }

    public class KodePos
    {
        public string getKodePos(Kelurahan kel)
        {
            string[] kodePos = {
                "40266", "40287", "40267", "40256", "40287",
                "40286", "40286", "40286", "40272", "40274", "40273"
            };
            return kodePos[(int)kel];
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            KodePos tableKodePos = new KodePos();
            Console.WriteLine("=== Implementasi Table-Driven Kode Pos ===");

            Console.WriteLine("Kelurahan Batununggal \t: " + tableKodePos.getKodePos(Kelurahan.Batununggal));
            Console.WriteLine("Kelurahan Kujangsari \t: " + tableKodePos.getKodePos(Kelurahan.Kujangsari));
            Console.WriteLine("Kelurahan Mengger \t: " + tableKodePos.getKodePos(Kelurahan.Mengger));

            Console.WriteLine("\nTekan Enter untuk melanjutkan...");
            Console.ReadLine();
        }
    }
}