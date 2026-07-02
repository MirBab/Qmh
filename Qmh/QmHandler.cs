using System.Collections.Concurrent;
using System.ComponentModel.Design;

namespace Qmh
{
    public class QmHandler
    {
        public string Name { get; }
        private readonly BlockingCollection<QmhMessage> _queue;
        private readonly List<string> InMessage = [];
        public string[] WaitingMessages { get { return [.. InMessage]; } }
        public int count { get { return _queue.Count; } }
        public QmHandler(string name, int size = -1)
        {
            Name = name;
            if (size < 1)
                _queue = new();
            else
                _queue = new(size);
        }
        public QmHandler(string name, IEnumerable<QmhMessage>? init, int size = -1)
        {
            Name = name;
            int qSize = -1;
            bool enqueue = false;
            // determine queue size
            if (init is null || init.Count() < 1)
                qSize = size;
            else
            {
                qSize = Math.Max(size, init.Count());
                enqueue = true;
            }
            // instance queue
            if (qSize < 1)
                _queue = new();
            else
                _queue = new(qSize);
            // enqueue
            if (enqueue)
            {
                foreach(var elem in init!)
                {
                    if (!Enqueue(elem))
                        throw new Exception($"Unable to enqueue message \'{elem.Msg}\' in queue \'{Name}\'");
                }
            }
        }
        
        #region Enqueue
        public bool Enqueue(string msg)
        {
            try
            {
                QmhMessage message = new(msg);
                return Enqueue(message);
            }
            catch
            { return false; }
        }
        public bool Enqueue(string msg, object data)
        {
            try
            {
                QmhMessage message = new(msg, data);
                return Enqueue(message);
            }
            catch
            { return false; }
        }
        public bool Enqueue(QmhMessage message)
        {
            try
            {
                _queue.Add(message);
                message.SetEnqueueData(Name);
                InMessage.Add(message.Msg);
                return true;
            }
            catch
            { return false; }
        }
        public bool Enqueue(IEnumerable<string> messages)
        {
            bool all = true;
            foreach (var msg in messages)
            {
                all &= Enqueue(msg);
            }
            return all;
        }
        public bool Enqueue(IEnumerable<QmhMessage> messages)
        {
            bool all = true;
            foreach (var msg in messages)
            {
                all &= Enqueue(msg);
            }
            return all;
        }
        #endregion
        
        #region Dequeue
        async public Task<QmhMessage?> Dequeue(uint timeout = 10000, string? defMsg = "timeout")
        {
            QmhMessage? msgOut;
            var tout = _queue.TryTake(out msgOut,
                                      TimeSpan.FromMilliseconds(timeout));
            if (tout && defMsg is not null)
            {
                InMessage.RemoveAt(0);
                msgOut = new(defMsg);
            }
            return msgOut;
        }
        public IEnumerable<QmhMessage>? Flush()
        {
            int cnt = 0;
            List<QmhMessage> toReturn = [];
            while (_queue.TryTake(out QmhMessage? msg))
            {
                if (msg is not null)
                {
                    toReturn.Add(msg);
                    cnt++;
                }
            }
            if (cnt == 0)
                return null;
            InMessage.Clear();
            return toReturn;
        }
        #endregion

        #region Preview
        public QmhMessage? Peek(int idx = 0)
        {
            if ((_queue.Count == 0) || (idx >= _queue.Count))
                return null;
            return _queue.ElementAt(idx);
        }
        public QmhMessage? Peek(string msg)
        {
            msg = new QmhMessage(msg).Msg;
            if (InMessage.Contains(msg))
            {
                var idx = InMessage.IndexOf(msg);
                return Peek(idx);
            }
            else
                return null;
            
        }
        #endregion
    }
}
