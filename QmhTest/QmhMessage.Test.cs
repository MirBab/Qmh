using Qmh;

namespace QmhTest
{
    [TestClass]
    public class QmhMessageTests
    {
        #region Test Costruttore QmhMessage (Casi Limite)

        [TestMethod]
        // [ExpectedException(typeof(InvalidDataException))]
        public void QmhMessage_InvalidEmptyMessage()
        {
            // Arrange & Act
            Action act = () => new QmhMessage("");
            Assert.Throws<InvalidDataException>(act);

            // Assert gestito dall'attributo ExpectedException
        }

        [TestMethod]
        public void QmhMessage_TrimAndValue()
        {
            // Arrange & Act
            var msg = new QmhMessage("ThisMessage");

            // Assert
            Assert.AreEqual("THISMESSAGE", msg.Msg);
            // Arrange & Act
            double val = 3.2319;
            msg = new QmhMessage("ThisMessage", val);
            // Assert
            Assert.AreEqual("THISMESSAGE", msg.Msg);
            Assert.AreEqual(val, Convert.ToDouble(msg.Content));
        }

        [TestMethod]
        public void QmhMessage_EnqueueData()
        {
            // Arrange & Act
            var msg = new QmhMessage("ThisMessage", 169);
            string[] steps = ["A", "B", "C", "D"];
            List<DateTime> time = [];
            foreach(var step in steps)
            {
                msg.SetEnqueueData(step);
                time.Add(DateTime.Now);
                Thread.Sleep(2000);
            }
            int i = 0;
            foreach (var t in time)
            {
                Assert.AreEqual(steps[i], msg.Sender[i]);
                var mSeconds = (t - msg.StartTime[i++]).TotalMilliseconds;
                Console.WriteLine($"TimeGap: {mSeconds}mS");
                Assert.IsLessThan(50, mSeconds);
            }
            msg.ResetEnqueueData();
            Assert.AreEqual(0, msg.Sender.Count());
            Assert.AreEqual(0, msg.StartTime.Count());
        }

        #endregion

    }
}