using MyLibrary;
using System;
using System.Collections.Concurrent;
using System.Globalization;
class Program
{
    static void Main()
    {
        Banca banca = new Banca("Banca BPER");
        int scelta = 0;

        do
        {
            Console.WriteLine("=== MENU BANCA ===");
            Console.WriteLine("1) Aggiungi intestatario");
            Console.WriteLine("2) Aggiungi prestito");
            Console.WriteLine("3) Cerca prestiti di un intestatario");
            Console.WriteLine("4) Totale prestiti di un intestatario");
            Console.WriteLine("5) Esci");
            Console.WriteLine();
            Console.Write("Scelta: ");

            if (!int.TryParse(Console.ReadLine(), out scelta))
            {
                Console.WriteLine("Inserisci un numero valido!");
                Console.ReadKey();
                continue;
            }

            switch (scelta)
            {
                case 1:
                    AggiungiCliente(banca);
                    break;

                case 2:
                    AggiungiPrestito(banca);
                    break;

                case 3:
                    CercaPrestito(banca);
                    break;

                case 4:
                    TotalePrestiti(banca);
                    break;
            }

        } while (scelta != 5);
    }

    //Funzioni

    static void AggiungiCliente(Banca banca)
    {
        Console.WriteLine();
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Cognome: ");
        string cognome = Console.ReadLine();

        Console.Write("Codice fiscale: ");
        string codiceFiscale = Console.ReadLine();

        Console.Write("Stipendio: ");
        double stipendio = double.Parse(Console.ReadLine());

        if (banca.CercaCliente(codiceFiscale) != null)
        {
            Console.WriteLine();
            Console.WriteLine("Cliente già presente!");
            Console.WriteLine();
            return;
        }

        Cliente cliente = new Cliente(nome, cognome, codiceFiscale, stipendio);
        banca.AggiungiCliente(cliente);

        Console.WriteLine();
        Console.WriteLine("Cliente aggiunto con successo!");
        Console.WriteLine();
    }

    static void AggiungiPrestito(Banca banca)
    {
        Console.WriteLine();
        Console.Write("Codice fiscale intestatario: ");
        string codiceFiscale = Console.ReadLine();

        Cliente intestatario = banca.CercaCliente(codiceFiscale);

        if (intestatario == null)
        {
            Console.WriteLine();
            Console.WriteLine("Cliente non trovato!");
            return;
        }

        Console.Write("Ammontare prestito: ");
        if (!double.TryParse(Console.ReadLine(), out double ammontare) || ammontare < 0)
        {
            Console.WriteLine();
            Console.WriteLine("Importo non valido!");
            return;
        }

        Console.Write("Numero rate: ");
        if (!int.TryParse(Console.ReadLine(), out int rata) || rata < 0)
        {
            Console.WriteLine();
            Console.WriteLine("Rata non valida!");
            return;
        }

        Console.Write("Data inizio: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataInizio) || dataInizio < DateTime.Now)
        {
            Console.WriteLine();
            Console.WriteLine("Data non corretta!");
            return;
        }

        Console.Write("Data fine: ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataFine) || dataFine < dataInizio)
        {
            Console.WriteLine();
            Console.WriteLine("Data non corretta!");
            return;
        }

        Prestito p = new Prestito(intestatario, ammontare, rata, dataInizio, dataFine);

        banca.AggiungiPrestito(p);

        Console.WriteLine();
        Console.WriteLine("Prestito aggiunto correttamente!");
        Console.WriteLine();
    }

    static void CercaPrestito(Banca banca)
    {
        Console.WriteLine();
        Console.Write("Codice fiscale intestatario: ");
        string codiceFiscale = Console.ReadLine();

        Console.WriteLine();
        foreach (var p in banca.Prestiti)
        {
            if (p.Intestatario.CodiceFiscale == codiceFiscale)
            {
                Console.WriteLine(p);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Prestito non trovato!");
                Console.WriteLine();
            }
        }
    }

    static void TotalePrestiti(Banca banca)
    {
        Console.Write("Codice fiscale intestatario: ");
        string codiceFiscale = Console.ReadLine();

        Console.WriteLine();

        double totale = 0;
        foreach (var p in banca.Prestiti)
        {
            if (p.Intestatario.CodiceFiscale == codiceFiscale)
            {
                totale += p.Ammontare;

                Console.WriteLine();
                Console.WriteLine($"Totale prestiti: {totale}");
                Console.WriteLine();
            }

            else
            {
                Console.WriteLine();
                Console.WriteLine("Prestito non trovato!");
                Console.WriteLine();
            }
        }
    }
}