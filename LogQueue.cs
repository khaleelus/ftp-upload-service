using ftp_logger.dto;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ftp_logger
{
    public class LogQueue
    {

        private static readonly object _lock = new object();
        public static ConcurrentQueue<LogMessageDetails> Queue { get; set; } = new ConcurrentQueue<LogMessageDetails>();
        public  void Add_To_Queue(LogMessageDetails message_in)
        {
            lock (_lock)
            {
                if (Queue == null)
                    Queue = new ConcurrentQueue<LogMessageDetails>();
                Queue.Enqueue(message_in);
            }
        }

        public LogMessageDetails? Read_From_Queue()
        {

            LogMessageDetails in_message = new LogMessageDetails();
            if (Queue.Count() == 0) return null;

            Boolean isvalid = Queue.TryDequeue(out in_message);
            if (isvalid) return in_message;
            else return null;
        }

        public static List<LogMessageDetails> GetMessages()
        {
            List<LogMessageDetails> messages = new List<LogMessageDetails>();

            lock (_lock)
            {
                while (Queue.TryDequeue(out LogMessageDetails message))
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

        public static void RemoveFromQueue(LogMessageDetails message)
        {

            if (Queue == null) return;

            Queue.TryDequeue(out message);
        }


    }
}
