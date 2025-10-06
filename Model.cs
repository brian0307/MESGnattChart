using System;
using System.Collections.Generic;

namespace MESGnattChart
{
    public class TaskItem
    {
        public string id { get; set; } = "";
        public string machine { get; set; } = "";
        public string job { get; set; } = "";
        public string op { get; set; } = "";
        public string plc { get; set; } = "";
        public DateTime start { get; set; }
        public DateTime end { get; set; }
        public int order { get; set; } // 同機台內排序
    }

    public class CellData { public string job { get; set; } = ""; public string op { get; set; } = ""; public string plc { get; set; } = ""; }

    public class ExcelPayload
    {
        public List<string> columns { get; set; } = new();
        public List<string> rows { get; set; } = new();
        public Dictionary<string, CellData> cells { get; set; } = new(); // key: "y,x"
    }

    public class WebEnvelope<T> { public string type { get; set; } = ""; public T? data { get; set; } }
}