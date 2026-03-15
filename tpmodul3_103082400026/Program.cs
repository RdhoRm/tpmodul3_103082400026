using System;
using static tpmodul3_103082400026.KodePos;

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
        public enum DoorState { Terkunci, Terbuka }
        public enum DoorTrigger { KunciPintu, BukaPintu }

        public class DoorMachine
        {
            public DoorState currentState = DoorState.Terkunci;

            public void UbahState(DoorTrigger trigger)
            {
                DoorState nextState = currentState;

                if (currentState == DoorState.Terkunci && trigger == DoorTrigger.BukaPintu)
                {
                    nextState = DoorState.Terbuka;
                }
                else if (currentState == DoorState.Terbuka && trigger == DoorTrigger.KunciPintu)
                {
                    nextState = DoorState.Terkunci;
                }
                else if (currentState == DoorState.Terkunci && trigger == DoorTrigger.KunciPintu)
                {
                    nextState = DoorState.Terkunci;
                }
                else if (currentState == DoorState.Terbuka && trigger == DoorTrigger.BukaPintu)
                {
                    nextState = DoorState.Terbuka;
                }

                currentState = nextState;

                if (currentState == DoorState.Terkunci)
                {
                    Console.WriteLine("Pintu terkunci");
                }
                else if (currentState == DoorState.Terbuka)
                {
                    Console.WriteLine("Pintu tidak terkunci");
                }
            }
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

            // Pemanggilan State-Based Construction 
            Console.WriteLine("\n=== Implementasi State-Based Construction ===");
            DoorMachine pintu = new DoorMachine();

            Console.WriteLine("State Awal: " + pintu.currentState);

            // Simulasi perubahan state
            pintu.UbahState(DoorTrigger.BukaPintu);  // Terkunci jadi Terbuka
            pintu.UbahState(DoorTrigger.BukaPintu);  // Terbuka jadi Terbuka
            pintu.UbahState(DoorTrigger.KunciPintu); // Terbuka jadi Terkunci
            pintu.UbahState(DoorTrigger.KunciPintu); // Terkunci jadi Terkunci
        }
    }
}