using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;
using OfficeOpenXml;

namespace MESGnattChart
{
    public partial class Form1 : Form
    {
        private ISideMenu sideMenu;
        private WebView2 web = new WebView2();

        private IInput _inputPage = default!;
        private IWebGantt _ganttPage = default!;

        private ExcelPayload _payload = new();
        private List<TaskItem> _tasks = new();

        private string _webRoot = "", _excelPath = "";

        public Form1()
        {
            InitializeComponent();
            this.Text = "Excel ? MES Gantt Demo (.NET 8)";
            this.Load += Form1_Load;

            sideMenu = new AnimatedSideMenu();
            this.Controls.Add(sideMenu.Control);

            sideMenu.AddButton("MES 甘特圖", 0, (s, e) => ShowGantt());
            sideMenu.AddButton("Excel 排程", 1, (s, e) => ShowInput());
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            web = new WebView2 { Dock = DockStyle.Fill };
            this.Controls.Add(web);
            await web.EnsureCoreWebView2Async();

            _webRoot = Path.Combine(AppContext.BaseDirectory, "web");
            Directory.CreateDirectory(_webRoot);
            _excelPath = Path.Combine(_webRoot, "schedule.xlsx");

            _inputPage = new Input(web, Path.Combine(_webRoot, "input.html"));
            _ganttPage = new WebGantt(web, Path.Combine(_webRoot, "gantt_view.html"));

            // 輸入頁 → 同步到 Gantt
            _inputPage.OnModelUpdated += payload =>
            {
                _payload = payload;
                _tasks = ProjectToTasks(_payload);
                _ganttPage.Render(_tasks);
            };
            // 輸入頁匯出
            _inputPage.OnExportRequested += payload =>
            {
                _payload = payload;
                SaveToExcel(_excelPath, _payload);
                _tasks = ProjectToTasks(_payload);
                _ganttPage.Render(_tasks);
                MessageBox.Show("已匯出 Excel 並同步至 Gantt");
            };
            // Gantt 拖曳排序 → 回推 Input
            _ganttPage.OnReorder += (machine, orderIds) =>
            {
                int seq = 0;
                foreach (var id in orderIds)
                {
                    var t = _tasks.FirstOrDefault(x => x.id == id && x.machine == machine);
                    if (t != null) t.order = seq++;
                }
                _payload = TasksBackToPayload(_tasks, _payload);
                _inputPage.SetModel(_payload);
                _ganttPage.Render(_tasks);
            };

            ShowInput(); // 預設先進輸入頁
        }

        private void ShowInput()
        {
            _ganttPage?.Detach();
            _inputPage.Navigate();
            _inputPage.SetModel(_payload);
        }

        private void ShowGantt()
        {
            _inputPage?.Detach();
            _ganttPage.Navigate();
            _ganttPage.Render(_tasks);
        }

        private void SaveToExcel(string path, ExcelPayload payload)
        {
            using var pkg = new ExcelPackage();
            var ws = pkg.Workbook.Worksheets.Add("Schedule");

            ws.Cells[1, 1].Value = "";
            for (int x = 0; x < payload.columns.Count; x++)
                ws.Cells[1, x + 2].Value = payload.columns[x];
            for (int y = 0; y < payload.rows.Count; y++)
                ws.Cells[y + 2, 1].Value = payload.rows[y];

            foreach (var kv in payload.cells)
            {
                var parts = kv.Key.Split(',');
                if (parts.Length != 2) continue;
                int y = int.Parse(parts[0]);
                int x = int.Parse(parts[1]);
                var c = kv.Value;
                ws.Cells[y + 2, x + 2].Value = $"{c.job} / {c.op} / PLC:{c.plc}";
            }

            ws.Cells.AutoFitColumns();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            pkg.SaveAs(new FileInfo(path));
        }

        private List<TaskItem> ProjectToTasks(ExcelPayload payload)
        {
            var list = new List<TaskItem>();
            var times = payload.columns;

            for (int y = 0; y < payload.rows.Count; y++)
            {
                string m = payload.rows[y];
                int order = 0;

                for (int x = 0; x < times.Count; x++)
                {
                    if (!payload.cells.TryGetValue($"{y},{x}", out var cell)) continue;
                    if (string.IsNullOrWhiteSpace(cell.job) &&
                        string.IsNullOrWhiteSpace(cell.op) &&
                        string.IsNullOrWhiteSpace(cell.plc)) continue;

                    if (!DateTime.TryParse(times[x], out var start)) continue;
                    var end = (x + 1 < times.Count && DateTime.TryParse(times[x + 1], out var nx)) ? nx : start.AddMinutes(30);

                    list.Add(new TaskItem
                    {
                        id = $"{m}-{y}-{x}",
                        machine = m,
                        job = cell.job,
                        op = cell.op,
                        plc = cell.plc,
                        start = start,
                        end = end,
                        order = order++
                    });
                }
            }
            return list;
        }

        private ExcelPayload TasksBackToPayload(List<TaskItem> tasks, ExcelPayload original)
        {
            var p = new ExcelPayload
            {
                columns = new List<string>(original.columns),
                rows = new List<string>(original.rows),
                cells = new Dictionary<string, CellData>()
            };
            foreach (var t in tasks)
            {
                var parts = t.id.Split('-');
                if (parts.Length < 3) continue;
                if (!int.TryParse(parts[^2], out int y)) continue;
                if (!int.TryParse(parts[^1], out int x)) continue;
                p.cells[$"{y},{x}"] = new CellData { job = t.job, op = t.op, plc = t.plc };
            }
            return p;
        }
    }
}