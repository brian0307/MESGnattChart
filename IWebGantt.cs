using System;
using System.Collections.Generic;

namespace MESGnattChart
{
    public interface IWebGantt
    {
        void Navigate();
        void Render(IEnumerable<TaskItem> tasks);
        void Detach();
        event Action<string /*machine*/, List<string> /*taskId order*/> OnReorder;
    }
}