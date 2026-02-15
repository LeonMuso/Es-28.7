namespace _28._7.Library;

public class Prenotazione
{
    public int NumeroPrenotazione { get; set; }
    public int Anno { get; set; }

    public DateTime DataPrenotazione { get; set; }
    public DateTime DataDal { get; set; }
    public DateTime DataAl { get; set; }

    public float TariffaGiornaliera { get; set; }
    public float Caparra { get; set; }

    public Cliente Cliente { get; set; }
    public Camera Camera { get; set; }

    public List<Servizio> Servizi { get; set; }

    public Prenotazione()
    {
    }

    public Prenotazione(int numeroPrenotazione, int anno, DateTime dataPrenotazione, DateTime dataDal, DateTime dataAl, float tariffaGiornaliera, float caparra, Cliente cliente, Camera camera, List<Servizio> servizi)
    {
        NumeroPrenotazione = numeroPrenotazione;
        Anno = anno;
        DataPrenotazione = dataPrenotazione;
        DataDal = dataDal;
        DataAl = dataAl;
        TariffaGiornaliera = tariffaGiornaliera;
        Caparra = caparra;
        Cliente = cliente;
        Camera = camera;
        Servizi = servizi;
    }

    public float CalcolaCostoTotale()
    {
        float soggiorno = TariffaGiornaliera * (DataAl - DataDal).Days;
        float servizi = 0;

        foreach (Servizio s in Servizi)
        {
            servizi += s.PrezzoUnitario * s.Quantita;
        }

        return soggiorno + servizi;
    }

    public override string ToString()
    {
        return "Prenotazione " + NumeroPrenotazione + "/" + Anno +
               " | Cliente: " + Cliente.Nome + " " + Cliente.Cognome +
               " | Camera: " + Camera.NumeroCamera +
               " | Dal " + DataDal.ToShortDateString() +
               " al " + DataAl.ToShortDateString();
    }


    public string SchedaRiassuntivaDeiCostiDellaPrenotazione()
    {
        float costoSoggiorno = TariffaGiornaliera * (DataAl - DataDal).Days;
        float costoServizi = 0;

        foreach (Servizio servizio in Servizi)
        {
            costoServizi += servizio.PrezzoUnitario * servizio.Quantita;
        }

        float costoTotale = costoSoggiorno + costoServizi;

        return "Scheda Riassuntiva Costi Prenotazione:\n" +
               $"Costo Soggiorno:{costoSoggiorno}\n" +
               $"Costo Servizi Aggiuntivi:{costoServizi}\n" +
               $"Caparra Versata: {this.Caparra}\n" +
               $"Costo Totale Prenotazione:{costoTotale}\n";

    }
    
    public string SchedaRiassuntivaDellaPrenotazione()
    {
        string testo = "";

        testo += "Scheda Riassuntiva Prenotazione:\n";
        testo += "Numero Prenotazione: " + NumeroPrenotazione + "\n";
        testo += "Anno: " + Anno + "\n";
        testo += "Data Prenotazione: " + DataPrenotazione.ToShortDateString() + "\n";
        testo += "Data Dal: " + DataDal.ToShortDateString() + "\n";
        testo += "Data Al: " + DataAl.ToShortDateString() + "\n";
        testo += "Tariffa Giornaliera: " + TariffaGiornaliera + "\n";
        testo += "Caparra: " + Caparra + "\n";
        testo += "Cliente: " + Cliente.Nome + " " + Cliente.Cognome + "\n";
        testo += "Camera Numero: " + Camera.NumeroCamera + "\n";
        testo += "Servizi Aggiuntivi:\n";

        foreach (Servizio servizio in Servizi)
        {
            testo += "- " + servizio.Descrizione + "\n";
            testo += "  Data: " + servizio.Data.ToShortDateString() + "\n";
            testo += "  Quantità: " + servizio.Quantita + "\n";
            testo += "  Prezzo Unitario: " + servizio.PrezzoUnitario + "\n";
        }

        return testo;
    }
}