using MyLibrary;

namespace TestProject
{
    [TestClass]
    public class TestBanca
    {
        [TestMethod]
        public void Test_AggiungiCliente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);

            //Act
            banca.AggiungiCliente(cliente);

            //Assert
            Assert.AreEqual(1, banca.Clienti.Count);
        }

        [TestMethod]
        public void Test_RimuoviCliente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);
            banca.AggiungiCliente(cliente);

            //Act
            banca.RimuoviCliente("CF");

            //Assert
            Assert.AreEqual(0, banca.Clienti.Count);
        }

        [TestMethod]
        public void Test_TotalePrestiti()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);
            Prestito p1 = new Prestito(cliente, 10000, 12, DateTime.Now, DateTime.Now.AddMonths(12));
            Prestito p2 = new Prestito(cliente, 20000, 10, DateTime.Now, DateTime.Now.AddMonths(10));

            banca.AggiungiPrestito(p1);
            banca.AggiungiPrestito(p2);

            //Act
            double totale = banca.TotalePrestiti("CF");

            //Assert
            Assert.AreEqual(30000, totale);
        }

        [TestMethod]
        public void Test_CercaPrestito()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);
            Prestito prestito1 = new Prestito(cliente, 10000, 12, DateTime.Now, DateTime.Now.AddMonths(12));
            Prestito prestito2 = new Prestito(cliente, 20000, 10, DateTime.Now, DateTime.Now.AddMonths(10));

            banca.AggiungiPrestito(prestito1);
            banca.AggiungiPrestito(prestito2);

            //Act
            List<Prestito> prestiti = banca.CercaPrestito("CF");

            //Assert
            Assert.AreEqual(2, prestiti.Count);
        }

        [TestMethod]
        public void Test_AggiungiPrestito()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);
            Prestito prestito = new Prestito(cliente, 10000, 12, DateTime.Now, DateTime.Now.AddMonths(12));

            //Act
            banca.Prestiti.Add(prestito);

            //Assert
            Assert.AreEqual(1, banca.Prestiti.Count);
        }

        [TestMethod]
        public void Test_CercaCliente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);

            banca.AggiungiCliente(cliente);

            //Act
            Cliente clienteTrovato = new Cliente();

            foreach (var c in banca.Clienti)
            {
                if (c.CodiceFiscale == "CF")
                {
                    clienteTrovato = c;
                    break;
                }
            }

            //Assert
            Assert.IsNotNull(clienteTrovato);
            Assert.AreEqual("Mario", clienteTrovato.Nome);
        }

        [TestMethod]
        public void Test_PrestitiCliente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente = new Cliente("Mario", "Rossi", "CF", 2500);
            Prestito prestito = new Prestito(cliente, 10000, 12, DateTime.Now, DateTime.Now.AddMonths(12));

            banca.Prestiti.Add(prestito);

            //Act
            List<Prestito> prestitiCliente = banca.CercaPrestito("CF");

            //Assert
            Assert.AreEqual(1, prestitiCliente.Count);
        }

        [TestMethod]
        public void Test_RimuoviPiuClienti()
        {
            Banca banca = new Banca("Banca BPER");
            Cliente cliente1 = new Cliente("Mario", "Rossi", "CF1", 2500);
            Cliente cliente2 = new Cliente("Luigi", "Bianchi", "CF2", 1500);

            banca.AggiungiCliente(cliente1);
            banca.AggiungiCliente(cliente2);

            //Act
            banca.RimuoviCliente("CF1");

            //Assert
            Assert.AreEqual(1, banca.Clienti.Count);
            Assert.AreEqual("Luigi", banca.Clienti[0].Nome);
        }

        [TestMethod]
        public void Test_NessunPrestitoTotale()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");

            //Act
            double totale = banca.TotalePrestiti("CF");

            //Assert
            Assert.AreEqual(0, totale);
        }

        [TestMethod]
        public void Test_CercaPrestito_Inesistente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");

            //Act
            List<Prestito> prestiti = banca.CercaPrestito("CF");

            //Assert
            Assert.AreEqual(0, prestiti.Count);
        }

        [TestMethod]
        public void Test_CercaCliente_Insesistente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");

            //Act
            Cliente clienteTrovato = banca.CercaCliente("CF");

            //Assert
            Assert.IsNull(clienteTrovato);
        }

        [TestMethod]
        public void Test_Prestiti_Cliente()
        {
            //Arrange
            Banca banca = new Banca("Banca BPER");
            Cliente cliente1 = new Cliente("Mario", "Rossi", "CF1", 1400);
            Cliente cliente2 = new Cliente("Luigi", "Bianchi", "CF2", 1500);

            Prestito prestito1 = new Prestito(cliente1, 10000, 12, DateTime.Now, DateTime.Now.AddYears(1));
            Prestito prestito2 = new Prestito(cliente2, 5000, 6, DateTime.Now, DateTime.Now.AddMonths(6));
            Prestito prestito3 = new Prestito(cliente1, 2000, 3, DateTime.Now, DateTime.Now.AddMonths(3));

            banca.Prestiti.Add(prestito1);
            banca.Prestiti.Add(prestito2);
            banca.Prestiti.Add(prestito3);

            //Act
            List<Prestito> prestitiMario = banca.PrestitiCliente("CF1");

            //Assert
            Assert.AreEqual(2, prestitiMario.Count);

            foreach (var p in prestitiMario)
            {
                Assert.AreEqual("CF1", p.Intestatario.CodiceFiscale);
            }
        }
    }
}