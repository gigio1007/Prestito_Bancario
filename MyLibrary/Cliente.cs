namespace MyLibrary
{
    public class Cliente
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string CodiceFiscale { get; set; }
        public double Stipendio { get; set; }

        public Cliente(string nome, string cognome, string codiceFiscale, double stipendio)
        {
            Nome = nome;
            Cognome = cognome;
            CodiceFiscale = codiceFiscale;
            Stipendio = stipendio;
        }

        public Cliente() { }

        public override string ToString()
        {
            return $"{Nome}, {Cognome} ({CodiceFiscale}) - {Stipendio}€";
        }
    }
}