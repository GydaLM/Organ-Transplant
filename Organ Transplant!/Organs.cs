/*Oppgave: Organ transplant!
Det har vært en akutt ulykke og Bernt ligger på sykehuset.

Han trenger en ny Nyre!

Heldigvis har fetteren hans Kåre to sunne Nyrer, og det er utført tester som tilsier at Kåre kan gi bort en av nyrene til Bernt
og det vil være en høy suksessrate for overlevelse!

Hjelp Bernt med å overleve!

Finn ut hva vi kan lage som objekter, og hva man kan lage som metoder i dette tilfellet.

Lag gjerne Console.WriteLine() - statements i koden slik at man ser hva som skjer!*/

namespace Organ_Transplant
{
    internal class Organs
    {
        List<Donors> donorsList = new List<Donors>
        {
            new Donors("Alex", "AB", 2, false),
            new Donors("Kåre", "AB", 2, true),
            new Donors("Mona", "AB", 1, true),
            new Donors("Bjarne", "O", 2, true),
            new Donors("Kjell", "O", 2, false),
            new Donors("Trond", "O", 2, false),
        };
        internal void Run()
        {
            Console.WriteLine("Bernt needs a new kidney, who will you ask? \nBernt has blood type AB, you need to find a matching donor");
            for(int i = 0; i < donorsList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {donorsList[i].Name}");
            }

            int tries = 0;
            while(tries < 5)
            {
                var menuChoice = Console.ReadKey();
                var number = (int)char.GetNumericValue(menuChoice.KeyChar);
                Donors chosen = donorsList[number - 1];

                if (chosen.BloodType == "AB" && chosen.AmtOfKidneys == 2 && chosen.Donating == true)
                {
                    Console.Clear();
                    Console.WriteLine("\nYou saved Bernt!");
                    return;
                }
                else
                {
                    switch (tries)
                    {
                        case 0:
                            Console.WriteLine("\nPlease try again");
                            break;
                        case 1:
                            Console.WriteLine("\nYou need to ask someone else");
                            break;
                        case 2:
                            Console.WriteLine("\nYou are running out of time! Hurry and ask someone else");
                            break;
                        case 3:
                            Console.WriteLine("\nThis is the last chance to ask someone!");
                            break;
                        default:
                            Console.Clear();
                            Console.WriteLine("\nBernt died while waiting for a new kidney...");
                            break;
                    }
                    //if(tries <4)
                    //{
                    //    Console.WriteLine("\nPlease try again!");
                    //}
                    //else
                    //{
                    //    Console.Clear();
                    //    Console.WriteLine("Bernt died while waiting for a new kidney");
                    //}
                }
                tries++;
            }
        }
    }
}
