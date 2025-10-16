using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Web.WebView2.WinForms;

namespace MESGnattChart
{
    public class WebGantt : IWebGantt
    {
        private readonly WebView2 _web;
        private readonly string _htmlPath;
        private bool _attached;

        public event Action<string, List<string>>? OnReorder;

        public WebGantt(WebView2 web, string htmlPath) { _web = web; _htmlPath = htmlPath; }

        public void Navigate() { _web.CoreWebView2.Navigate(new Uri(_htmlPath).AbsoluteUri); Attach(); }
        public void Render(IEnumerable<TaskItem> tasks)
            => _web.CoreWebView2.ExecuteScriptAsync($"window.renderGantt({JsonSerializer.Serialize(tasks)});");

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
                var env = JsonSerializer.Deserialize<WebEnvelope<ReorderPayload>>(msg);
                if (env?.type == "gantt.reorder" && env.data != null)
                    OnReorder?.Invoke(env.data.machine, env.data.order);
            }
            catch { }
        }

        private class ReorderPayload { public string machine { get; set; } = ""; public List<string> order { get; set; } = new(); }
    }
}