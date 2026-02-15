namespace _28._7.Library;

public class Albergo
{
    public List<Camera> Camere { get; set; }
    public List<Cliente> Clienti { get; set; }

    public List<Prenotazione> Prenotazioni { get; set; }

    public Albergo()
    {
    }
    public Albergo(List<Camera> camere, List<Cliente> clienti, List<Prenotazione> prenotazioni)
    {
        Camere = camere;
        Clienti = clienti;
        Prenotazioni = prenotazioni;
    }



    public Prenotazione RicercaPrenotazionePerAnnoENumero(int anno, int numero)
    {
        Prenotazione trovata = new();

        foreach (Prenotazione p in Prenotazioni)
        {
            if (p.Anno == anno && p.NumeroPrenotazione == numero)
            {
                trovata = p;
                break;
            }
                trovata = null;
        }
        return trovata;
    }

    public List<Prenotazione> RicercaPrenotazionePerNomeCognomeOData(string nome, string cognome, DateTime data)
    {
        List<Prenotazione> risultati = new List<Prenotazione>();

        foreach (Prenotazione p in Prenotazioni)
        {
            if ((p.Cliente.Nome == nome && p.Cliente.Cognome == cognome)
                || p.DataPrenotazione.Date == data.Date)
            {
                risultati.Add(p);
            }
        }
        return risultati;
    }

    public void ElencoPersoneAlbergo()
    {
        Console.WriteLine("Elenco Clienti dell'Albergo:");
        foreach (Cliente cliente in Clienti)
        {
            Console.WriteLine($"{cliente.Nome} {cliente.Cognome}");
        }

        Console.WriteLine("\n");
    }

    public override string ToString()
    {
        return $"Camere: {Camere.Count}\n " +
               $"Clienti: {Clienti.Count}\n" +
               $"Prenotazioni:{Prenotazioni.Count}\n";
    }


}