using System.Security.Cryptography;

namespace EsercizioImpiccato
{
    internal class Program
    {
        static int Tent(int difficolta, int tentativi) { // Funzione per assegnare in numero di tentativi in basse alla difficolta

            if (difficolta == 1) {

                tentativi = 7;

            }
            else if (difficolta == 2) {

                tentativi = 5;

            }
            else
            {

                tentativi = 3;

            }

                return tentativi;
        }//Fine funzione Tent

        static string SceltaParola( int difficolta, int categoria ) { //serve per scegliere la parola

            string[] animaliF = { "cane", "gatto", "elefante", "leone", "tigre" };
            string[] animaliM = { "cavallo", "coniglio", "orso", "lupo", "zebra" };
            string[] animaliD = { "coccodrillo", "delfino", "giraffa", "ippopotamo", "tartaruga" };

            string[] sportF = { "calcio", "basket", "tennis", "nuoto", "corsa" };
            string[] sportM = { "pallavolo", "pallamano", "atletica", "ciclismo", "canottaggio" };
            string[] sportD = { "equitazione", "paracadutismo", "ginnastica", "badminton", "taekwondo" };

            string[] cittaF = { "roma", "milano", "napoli", "torino", "palermo" };
            string[] cittaM = { "stoccolma", "gerusalemme", "Parigi", "Madrid", "Londra" };
            string[] cittaD = { "Copenaghen", "Reykjavik", "Albuquerque", "Katmandu", "Stoccarda" };

            string parola;

            Random rng = new Random();
            int pR = rng.Next(0, 5);

            if ( categoria == 1 ) {

                if (difficolta == 1)
                {

                    parola = animaliF[pR];

                }
                else if (difficolta == 2) {

                    parola = animaliM[pR];

                }
                else {

                    parola = animaliD[pR];

                }
            }
            else if ( categoria == 2 ) {

                if (difficolta == 1)
                {

                    parola = sportF[pR];

                }
                else if (difficolta == 2)
                {

                    parola = sportM[pR];

                }
                else
                {

                    parola = sportD[pR];

                }

            }

            else {

                if (difficolta == 1)
                {

                    parola = cittaF[pR];

                }
                else if (difficolta == 2)
                {

                    parola = cittaM[pR];

                }
                else
                {

                    parola = cittaD[pR];

                }

            }

            return parola;
        }//fine SceltaParola

        static string ParolaTrasformata(string parola) {

            string ParolaSegreta = "";

            for (int i = 0; i < parola.Length; i++)
            {
                ParolaSegreta = ParolaSegreta + "_";
            }

            return ParolaSegreta;

        }

        static void Main(string[] args)
        {

            

            Console.WriteLine("=================================");
            Console.WriteLine("|        SCEGLI CATEGORIA       |");
            Console.WriteLine("=================================");
            Console.WriteLine("| 1 | Animali                   |");
            Console.WriteLine("| 2 | Sport                     |");
            Console.WriteLine("| 3 | Città                     |");
            Console.WriteLine("=================================");
            int difficolta = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("=================================");
            Console.WriteLine("|     SELEZIONA DIFFICOLTÀ      |");
            Console.WriteLine("=================================)");
            Console.WriteLine("|  1  |  Facile                 |");
            Console.WriteLine("|  2  |  Media                  |");
            Console.WriteLine("|  3  |  Difficile              |");
            Console.WriteLine("=================================");
            int categoria = Convert.ToInt32(Console.ReadLine());

            int tentativi = 0;
            tentativi = Tent(difficolta, tentativi); //per assegnare il numero di tentativi
            Console.WriteLine("");
            Console.WriteLine("Hai " + Tent(difficolta, tentativi) + " tentativi");

            //Genero la parola
            string parola = SceltaParola(difficolta, categoria);
            //La traformo in trattini


            //la trasformo in trattini
            ParolaTrasformata(parola);
            Console.WriteLine(parola + ParolaTrasformata(parola));

            while (tentativi > 0) {

                Console.WriteLine("Vuoi indovinare la parola: (1=Si, 2=No)");
                string Ind = Console.ReadLine();

                if (Ind == parola)
                {

                    Console.WriteLine("Complimenti hai indovinato");
                    return;
                }
                else {

                    Console.WriteLine("Non hai indovinato");
                
                }

                Console.WriteLine("Dimmi una lettera");
                string lettera = Console.ReadLine();

            }


        }
    }
}