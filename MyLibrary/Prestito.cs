namespace MyLibrary
{
    public class Prestito
    {
        public Cliente Intestatario { get; set; }
        public double Ammontare { get; set; }
        public int Rata { get; set; }
        public DateTime DataInizio { get; set; }
        public DateTime DataFine { get; set; }

        public Prestito(Cliente intestatario, double ammontare, int rata, DateTime dataInizio, DateTime dataFine)
        {
            Intestatario = intestatario;
            Ammontare = ammontare;
            Rata = rata;
            DataInizio = dataInizio;
            DataFine = dataFine;
        }

        public override string ToString()
        {
            return $"Ammontare: {Ammontare}\nRata: {Rata}\nInizio: {DataInizio}\nFine: {DataFine}";
        }
    }
}