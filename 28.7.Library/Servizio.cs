namespace _28._7.Library
{
    public class Servizio
    {
        public DateTime Data { get; set; }
        public string Descrizione { get; set; }
        public int Quantita { get; set; }
        public float PrezzoUnitario { get; set; }

        public Servizio()
        {
        }
        public Servizio(DateTime data, string descrizione, int quantita, float prezzoUnitario)
        {
            Data = data;
            Descrizione = descrizione;
            Quantita = quantita;
            PrezzoUnitario = prezzoUnitario;
        }
    }
}
