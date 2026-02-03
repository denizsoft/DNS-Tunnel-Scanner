using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DnsTunnelScanner
{
    // کلاس برای نگهداری نتیجه هر اسکن
    public class ScanResult
    {
        public string Ip { get; set; }
        public long ResponseTime { get; set; }
        public string StatusMessage { get; set; } // پیام دقیق (Timeout, Refused, OK)
        public bool IsSuccess { get; set; }
        public int ThreadId { get; set; } // کدام ترد این کار را کرده
        public Color LogColor { get; set; }
    }
}
