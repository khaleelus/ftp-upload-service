using ftp_logger.dto;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ftp_logger
{
    public class TansactionLogQueue
    {

        private static readonly object _lock = new object();
        public static ConcurrentQueue<TransactionLogDetails> Queue { get; set; } = new ConcurrentQueue<TransactionLogDetails>();
        public void Add_To_Queue(TransactionLogDetails message_in)
        {
            lock (_lock)
            {
                if (Queue == null)
                    Queue = new ConcurrentQueue<TransactionLogDetails>();
                Queue.Enqueue(message_in);
            }
        }

        public TransactionLogDetails? Read_From_Queue()
        {

            TransactionLogDetails in_message = new TransactionLogDetails();
            if (Queue.Count() == 0) return null;

            Boolean isvalid = Queue.TryDequeue(out in_message);
            if (isvalid) return in_message;
            else return null;
        }

        public static List<TransactionLogDetails> GetMessages()
        {
            List<TransactionLogDetails> messages = new List<TransactionLogDetails>();

            lock (_lock)
            {
                while (Queue.TryDequeue(out TransactionLogDetails message))
                {
                    if (message == null) break;
                    messages.Add(message);
                }
            }
            return messages;
        }


        public static int GetCount()
        {
            if (Queue == null) return 0;
            return Queue.Count;
        }

        public static void RemoveFromQueue(TransactionLogDetails message)
        {

            if (Queue == null) return;

            Queue.TryDequeue(out message);
        }


    }
}
