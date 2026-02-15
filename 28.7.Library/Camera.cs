namespace _28._7.Library;

public class Camera
{
    public int NumeroCamera { get; set; }

    public string Descrizione { get; set; }

    public string Tipologia { get; set; } //singola/Doppia

    public List<Prenotazione> Prenotazioni { get; set; } = new List<Prenotazione>();

    public Camera()
    {
    }
    public Camera(int numeroCamera, string descrizione, string tipologia)
    {
        NumeroCamera = numeroCamera;
        Descrizione = descrizione;
        Tipologia = tipologia;
    }

    public override string ToString()
    {
        return $"{NumeroCamera} {Descrizione} {Tipologia}";
    }
    public void AggiungiPrenotazione(Prenotazione p)
    {
        Prenotazioni.Add(p);
    }
}