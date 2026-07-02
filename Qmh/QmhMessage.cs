using System;
using System.Collections.Generic;
using System.Text;

namespace Qmh
{
    public class QmhMessage
    {
        public string Msg { get; private set; }
        public object? Content { get; private set; }
        private List<string> SenderLog;
        public string[] Sender
        { get { return [.. SenderLog]; } }
        private List<DateTime> StartTimeLog;
        public DateTime[] StartTime
        { get { return [.. StartTimeLog]; } }

        public QmhMessage(string message, object? content = null)
        {
            if ((message is null) || (message == string.Empty))
                throw new InvalidDataException("Queue message cannot be null or empty");
            Msg = TrimMessage(message);
            Content = content;
            SenderLog = [];
            StartTimeLog = [];
        }
        private static string TrimMessage(string msgIn)
        {
            return msgIn.ToUpper();
        }
        public void SetEnqueueData(string qName)
        {
            SenderLog.Add(qName);
            StartTimeLog.Add(DateTime.Now);
        }
        public void ResetEnqueueData()
        {
            SenderLog.Clear();
            StartTimeLog.Clear();
        }
    }
}
