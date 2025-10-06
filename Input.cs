using System;
using System.Text.Json;
using Microsoft.Web.WebView2.WinForms;

namespace MESGnattChart
{
    public class Input : IInput
    {
        private readonly WebView2 _web;
        private readonly string _htmlPath;
        private bool _attached;

        public event Action<ExcelPayload>? OnModelUpdated;
        public event Action<ExcelPayload>? OnExportRequested;

        public Input(WebView2 web, string htmlPath) { _web = web; _htmlPath = htmlPath; }

        public void Navigate() { _web.CoreWebView2.Navigate(new Uri(_htmlPath).AbsoluteUri); Attach(); }
        public void SetModel(ExcelPayload payload)
            => _web.CoreWebView2.ExecuteScriptAsync($"window.setInputModel({JsonSerializer.Serialize(payload)});");

        public void Detach()
        {
            if (!_attached) return;
            _web.CoreWebView2.WebMessageReceived -= OnMsg;
            _attached = false;
        }

        private void Attach()
        {
            if (_attached) return;
            _web.CoreWebView2.WebMessageReceived += OnMsg;
            _attached = true;
        }

        private void OnMsg(object? s, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            var msg = e.TryGetWebMessageAsString();
            if (string.IsNullOrWhiteSpace(msg)) return;
            try
            {
                using var doc = JsonDocument.Parse(msg);
                var root = doc.RootElement;
                var type = root.GetProperty("type").GetString() ?? "";
                var dataJson = root.GetProperty("data").GetRawText();
                var payload = JsonSerializer.Deserialize<ExcelPayload>(dataJson);
                if (payload == null) return;

                if (type == "input.modelChanged") OnModelUpdated?.Invoke(payload);
                else if (type == "input.saveExcel") OnExportRequested?.Invoke(payload);
            }
            catch { }
        }
    }
}