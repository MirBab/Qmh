using Qmh;

namespace QmhTest
{
    [TestClass]
    public class QmHandlerTests
    {
        #region Test Costruttori Qmh

        [TestMethod]
        public void Costruttore_Semplice_InizializzaCorrettamente()
        {
            // Arrange & Act
            var qmh = new QmHandler("CodaTest", 10);

            // Assert
            Assert.AreEqual("CodaTest", qmh.Name);
            Assert.AreEqual(0, qmh.count);
            Assert.AreEqual(0, qmh.WaitingMessages.Length);
        }

        [TestMethod]
        public void Costruttore_ConInizializzazione_PopolaLaCodaEMaiuscole()
        {
            // Arrange
            var messaggiIniziali = new List<QmhMessage>
            {
                new QmhMessage("msg1"),
                new QmhMessage("msg2")
            };

            // Act
            var qmh = new QmHandler("CodaInizializzata", messaggiIniziali);

            // Assert
            Assert.AreEqual(2, qmh.count);
            Assert.AreEqual(2, qmh.WaitingMessages.Length);
            // Nota il ToUpper() applicato dalla classe QmhMessage
            Assert.AreEqual("MSG1", qmh.WaitingMessages[0]);
            Assert.AreEqual("MSG2", qmh.WaitingMessages[1]);
        }

        #endregion

        #region Test Enqueue

        [TestMethod]
        public void Enqueue_StringaSingola_AggiungeTracciandoSender()
        {
            // Arrange
            var qmh = new QmHandler("CodaA");

            // Act
            bool risultato = qmh.Enqueue("test");

            // Assert
            Assert.IsTrue(risultato);
            Assert.AreEqual(1, qmh.count);
            Assert.AreEqual("TEST", qmh.WaitingMessages[0]);

            // Recuperiamo l'elemento (tramite flush temporaneo) per testare gli interni di QmhMessage
            var elementoInCoda = qmh.Flush()!.First();
            Assert.AreEqual("CodaA", elementoInCoda.Sender[0]);
            Assert.AreEqual(1, elementoInCoda.StartTime.Count());
        }

        [TestMethod]
        public void Enqueue_StringaEContent_AggiungeCorrettamente()
        {
            // Arrange
            var qmh = new QmHandler("CodaDati");
            var mioOggetto = new { Id = 123, Stato = "Attivo" };

            // Act
            bool risultato = qmh.Enqueue("messaggio", mioOggetto);

            // Assert
            Assert.IsTrue(risultato);

            var elementoInCoda = qmh.Flush().First();
            Assert.IsNotNull(elementoInCoda.Content);
            Assert.AreEqual(mioOggetto, elementoInCoda.Content);
        }

        [TestMethod]
        public void Enqueue_ListaDiStringhe_AggiungeTuttiGliElementi()
        {
            // Arrange
            var qmh = new QmHandler("CodaMultipla");
            var listaStringhe = new List<string> { "primo", "secondo" };

            // Act
            bool risultato = qmh.Enqueue(listaStringhe);

            // Assert
            Assert.IsTrue(risultato);
            Assert.AreEqual(2, qmh.count);
            CollectionAssert.AreEqual(new string[] { "PRIMO", "SECONDO" }, qmh.WaitingMessages);
        }

        #endregion

        #region Test Dequeue

        [TestMethod]
        public async Task Dequeue_CodaVuota_VaInTimeoutERitornaNull()
        {
            // Arrange
            var qmh = new QmHandler("CodaVuota");

            // Act (Usa 10ms per non rallentare l'esecuzione dei test)
            var risultato = await qmh.Dequeue(10, "timeout");

            // Assert
            Assert.IsNull(risultato);
        }

        [TestMethod]
        public async Task Dequeue_ConElementoPresente_RimuoveDaWaitingMessagesESovrascrive()
        {
            // Arrange
            var qmh = new QmHandler("CodaLavoro");
            qmh.Enqueue("LAVORA");

            // Act
            var risultato = await qmh.Dequeue(1000, "rimpiazzo");

            // Assert
            Assert.IsNotNull(risultato);
            // Conferma la logica attuale dell'if interno a Dequeue: 
            // se l'estrazione ha successo, sovrascrivi con il defMsg passato ("rimpiazzo" diventa "RIMPIAZZO")
            Assert.AreEqual("RIMPIAZZO", risultato.Msg);
            Assert.AreEqual(0, qmh.WaitingMessages.Length); // Rimosso da InMessage correttamente
        }

        #endregion

        #region Test Flush

        [TestMethod]
        public void Flush_ReadElementsAndVerifyEmptyness()
        {
            // Arrange
            var qmh = new QmHandler("CodaFlush");
            string[] toEnqueue = ["M1", "M2", "M3", "M4", "M5", "M6"];
            qmh.Enqueue(toEnqueue);

            // Act
            var enumerable = qmh.Flush();

            // Assert
            Assert.IsNotNull(enumerable);
            var estratti = enumerable.ToArray();
            Assert.AreEqual(toEnqueue.Length, enumerable.Count());
            int i = 0;
            foreach(var msg in enumerable)
            {
                Assert.AreEqual(toEnqueue[i++], msg.Msg);
                Assert.IsNull(msg.Content);
            }
            Assert.AreEqual(0, qmh.count);
            Assert.IsNull(qmh.Flush());
        }

        #endregion
        
        #region Test Peek
        [TestMethod]
        public void Peek_VerifyNotRemoving()
        {
            // Arrange
            var qmh = new QmHandler("CodaPeek");
            string[] toEnqueue = ["M1", "M2", "M3", "M4", "M5", "M6"];
            qmh.Enqueue(toEnqueue);
            Assert.AreEqual(6, qmh.count);

            // Act & assert
            var peek = qmh.Peek(4);
            Assert.IsNotNull(peek);
            Assert.AreEqual("M5", peek.Msg);
            Assert.AreEqual(6, qmh.count);
            // Act & assert
            peek = qmh.Peek();
            Assert.IsNotNull(peek);
            Assert.AreEqual("M1", peek.Msg);
            Assert.AreEqual(6, qmh.count);
        }
        [TestMethod]
        public void Peek_ByMessageString()
        {
            // Arrange
            var qmh = new QmHandler("CodaPeek");
            string[] toEnqueue = ["M1", "M2", "M3", "M4", "M5", "M6"];
            int cnt = 1;
            foreach(var msg in toEnqueue)
            {
                qmh.Enqueue(msg, 1.11111 * cnt++);
            }
            Assert.AreEqual(6, qmh.count);

            // Act & assert
            var peek = qmh.Peek("M4");
            Assert.IsNotNull(peek);
            Assert.AreEqual("M4", peek.Msg);
            Assert.AreEqual(6, qmh.count);
            Console.WriteLine($"Msg: {peek.Msg} --> Val: {peek.Content}");
            // Act & assert
            peek = qmh.Peek("M2");
            Assert.IsNotNull(peek);
            Assert.AreEqual("M2", peek.Msg);
            Assert.AreEqual(6, qmh.count);
            Console.WriteLine($"Msg: {peek.Msg} --> Val: {peek.Content}");
        }
        #endregion
    }
}