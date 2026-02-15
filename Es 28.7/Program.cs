using _28._7.Library;

namespace Es_28._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Albergo albergo = new Albergo()
            {
                Camere = new List<Camera>(),
                Clienti = new List<Cliente>(),
                Prenotazioni = new List<Prenotazione>()
            };

            Cliente cliente1 = new Cliente("Mario", "Rossi", "RSSMRA80A01H501U", "Roma", "RM", "mario.rossi@gmail.com", "1234567890");
            Cliente cliente2 = new Cliente("Luigi", "Bianchi", "BNCLGU85B02F205X", "Milano", "MI", "luigi.bianchi@gmail.com", "9876543210");
            Cliente cliente3 = new Cliente("Giulia", "Verdi", "VRDGGL90C03D325Y", "Napoli", "NA", "giuliaVerdi@libero.it", "4567891230");
            Cliente cliente4 = new Cliente("Anna", "Neri", "NRRANN95D04E415Z", "Torino", "TO", "annaNeri123@hotmail.com", "3216549870");

            albergo.Clienti.Add(cliente1);
            albergo.Clienti.Add(cliente2);
            albergo.Clienti.Add(cliente3);
            albergo.Clienti.Add(cliente4);

            Camera camera1 = new Camera(101, "Camera Singola con Vista Mare", "Singola");
            Camera camera2 = new Camera(102, "Camera Doppia con Balcone", "Doppia");

            albergo.Camere.Add(camera1);
            albergo.Camere.Add(camera2);

            Prenotazione prenotazione = new Prenotazione()
            {
                NumeroPrenotazione = 1,
                Anno = 2024,
                DataPrenotazione = DateTime.Now,
                DataDal = new DateTime(2024, 6, 15),
                DataAl = new DateTime(2024, 6, 20),
                TariffaGiornaliera = 100.0f,
                Caparra = 200.0f,
                Cliente = cliente1,
                Camera = camera1,
                Servizi = new List<Servizio>()
            };

            Servizio servizio1 = new Servizio(new DateTime(2024, 6, 15), "Colazione in camera", 2, 12);
            Servizio servizio2 = new Servizio(new DateTime(2024, 6, 16), "Spa e Centro Benessere", 1, 50);
            prenotazione.Servizi.Add(servizio1);
            prenotazione.Servizi.Add(servizio2);

            albergo.Prenotazioni.Add(prenotazione);

            albergo.ElencoPersoneAlbergo();

            albergo.RicercaPrenotazionePerAnnoENumero(2024, 1);

            albergo.RicercaPrenotazionePerNomeCognomeOData("Mario", "Rossi", DateTime.Now);
            string p1 = "a";
            string p2 = "b";
            foreach (Prenotazione p in albergo.Prenotazioni)
            {
                p1 = p.SchedaRiassuntivaDeiCostiDellaPrenotazione();

                p2 = p.SchedaRiassuntivaDellaPrenotazione();
            }

            Console.WriteLine(p2);
            Console.WriteLine(p1);
        }
    }
}
