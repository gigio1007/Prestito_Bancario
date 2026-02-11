namespace MyLibrary
{
    public class Banca
    {
        public string Nome { get; set; }
        public List<Cliente> Clienti { get; set; }
        public List<Prestito> Prestiti { get; set; }
        public Cliente Cliente { get; set; }

        public Banca(string nome)
        {
            Nome = nome;
            Clienti = new List<Cliente>();
            Prestiti = new List<Prestito>();
        }

        public void AggiungiPrestito(Prestito prestito)
        {
            this.Prestiti.Add(prestito);
        }

        public double TotalePrestiti(string codiceFiscale)
        {
            double totale = 0;
            foreach (var p in this.Prestiti)
            {
                if (p.Intestatario.CodiceFiscale == codiceFiscale)
                    totale = p.Ammontare;
            }

            return totale;
        }

        public List<Prestito> CercaPrestito(string codiceFiscale)
        {
            List<Prestito> prestitiCliente = new List<Prestito>();

            foreach (var p in this.Prestiti)
            {
                if (p.Intestatario.CodiceFiscale == codiceFiscale)
                    prestitiCliente.Add(p);
            }

            return prestitiCliente;
        }

        public void AggiungiCliente(Cliente cliente)
        {
            Clienti.Add(cliente);
        }

        public void RimuoviCliente(string codiceFiscale)
        {
            List<Cliente> clientiDaRimuovere = new List<Cliente>();

            foreach (var c in this.Clienti)
            {
                if (c.CodiceFiscale == codiceFiscale)
                    clientiDaRimuovere.Add(c);
            }
        }

        public Cliente CercaCliente(string codiceFiscale)
        {
            foreach (var c in this.Clienti)
            {
                if (c.CodiceFiscale == codiceFiscale)
                    return c;
            }

            return null;
        }

        public List<Prestito> PrestitiCliente(string codiceFiscale)
        {
            List<Prestito> prestitiCliente = new List<Prestito>();

            foreach (var p in this.Prestiti)
            {
                if (p.Intestatario.CodiceFiscale == codiceFiscale)
                    prestitiCliente.Add(p);
            }

            return prestitiCliente;
        }
    }
}