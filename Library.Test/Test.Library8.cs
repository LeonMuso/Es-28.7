using _28._7.Library;

namespace Library.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void Test_RicercaPrenotazionePerAnnoENumero_NonTrovata()
        {
            //Arrange
            Albergo albergo = new Albergo();
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            //Act
            albergo.Camere.Add(c1);
            albergo.Clienti.Add(cl1);
            albergo.Prenotazioni.Add(p1);
            Prenotazione nonTrovata = albergo.RicercaPrenotazionePerAnnoENumero(2023, 99);
            //Assert
        }

        [TestMethod]
        public void Test_RicercaPrenotazionePerNomeCognomeOData_NomeCognome()
        {
            //Arrange
            Albergo albergo = new Albergo()
            {
                Camere = new List<Camera>(),
                Clienti = new List<Cliente>(),
                Prenotazioni = new List<Prenotazione>()
            };
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            //Act
            albergo.Camere.Add(c1);
            albergo.Clienti.Add(cl1);
            albergo.Prenotazioni.Add(p1);
            List<Prenotazione> risultati = albergo.RicercaPrenotazionePerNomeCognomeOData("Mario", "Rossi", DateTime.MinValue);
            //Assert
            Assert.AreEqual(1, risultati.Count);
            Assert.AreEqual(p1, risultati[0]);
        }

        [TestMethod]
        public void Test_RicercaPrenotazionePerNomeCognomeOData_Data()
        {
            //Arrange
            Albergo albergo = new Albergo()
            {
                Camere = new List<Camera>(),
                Clienti = new List<Cliente>(),
                Prenotazioni = new List<Prenotazione>()
            };
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Camera c2 = new Camera(102, "Balcone", "Doppia");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Cliente cl2 = new Cliente("Luca", "Bianchi", "BNCLCU", "Milano", "MI", "l@b.it", "456");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            Prenotazione p2 = new Prenotazione(
                2, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 10),
                100, 0, cl2, c2, new List<Servizio>()
            );
            //Act
            albergo.Camere.Add(c1);
            albergo.Clienti.Add(cl1);
            albergo.Camere.Add(c2);
            albergo.Clienti.Add(cl2);
            albergo.Prenotazioni.Add(p1);
            albergo.Prenotazioni.Add(p2);
            List<Prenotazione> risultati = albergo.RicercaPrenotazionePerNomeCognomeOData("Non", "Esiste", DateTime.Today);
            //Arrange
            Assert.AreEqual(2,risultati.Count);
        }


        [TestMethod]
        public void Test_CalcoloCostoTotale_SenzaServizi_ZeroGiorni()
        {
            //Arrange
            Camera c2 = new Camera(102, "Balcone", "Doppia");
            Cliente cl2 = new Cliente("Luca", "Bianchi", "BNCLCU", "Milano", "MI", "l@b.it", "456");

            Prenotazione p2 = new Prenotazione(
                2, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 10),
                100, 0, cl2, c2, new List<Servizio>()
            );
            //Act
            float totale = p2.CalcolaCostoTotale();
            //Assert
            Assert.AreEqual(0, totale);
        }


        [TestMethod]
        public void Test_AggiuntaPrenotazioni()
        {
            //Arrange
            Albergo albergo = new Albergo()
            {
                Camere = new List<Camera>(),
                Clienti = new List<Cliente>(),
                Prenotazioni = new List<Prenotazione>()
            };
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Cliente cl2 = new Cliente("Luca", "Bianchi", "BNCLCU", "Milano", "MI", "l@b.it", "456");
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Camera c2 = new Camera(102, "Balcone", "Doppia");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            Prenotazione p2 = new Prenotazione(
                2, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 10),
                100, 0, cl2, c2, new List<Servizio>()
            );
            //Act
            albergo.Camere.Add(c1);
            albergo.Camere.Add(c2);
            albergo.Clienti.Add(cl1);
            albergo.Clienti.Add(cl2);
            albergo.Prenotazioni.Add(p1);
            albergo.Prenotazioni.Add(p2);
            //Assert
            Assert.AreEqual(2, albergo.Prenotazioni.Count);
        }

        [TestMethod]
        public void Test_RicercaPrenotazionePerAnnoENumero_Trovata()
        {
            Albergo albergo = new Albergo()
            {
                Camere = new List<Camera>(),
                Clienti = new List<Cliente>(),
                Prenotazioni = new List<Prenotazione>()
            };
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            //Act
            albergo.Prenotazioni.Add(p1);
            Prenotazione trovata = albergo.RicercaPrenotazionePerAnnoENumero(2024, 1);
            //Assert
            Assert.IsNotNull(trovata);
            Assert.AreEqual(1, trovata.NumeroPrenotazione);
            Assert.AreEqual(cl1, trovata.Cliente);
        }

        [TestMethod]
        public void Test_CalcoloCostoTotale_ConServizi()
        {
            //Arrange
            Camera c1 = new Camera(101, "Vista mare", "Singola");
            Cliente cl1 = new Cliente("Mario", "Rossi", "RSSMRA", "Roma", "RM", "m@r.it", "123");
            Prenotazione p1 = new Prenotazione(
                1, 2024, DateTime.Today,
                new DateTime(2024, 3, 10),
                new DateTime(2024, 3, 15),
                50, 100, cl1, c1, new List<Servizio>()
            );
            //Act
            p1.Servizi.Add(new Servizio(DateTime.Today, "Colazione", 5, 3));
            p1.Servizi.Add(new Servizio(DateTime.Today, "Spa", 1, 20));
            float totale = p1.CalcolaCostoTotale();
            //Assert
            Assert.AreEqual(285, totale);
        }


    }
}
