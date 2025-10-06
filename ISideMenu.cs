using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MESGnattChart
{
    internal interface ISideMenu
    {
        Control Control { get; } // 傳出 panel 本體，讓 Form 加到畫面上
        void AddLabel(string text, EventHandler? onClick = null);
        void AddButton(string text, EventHandler? onClick = null); 
        void AddButton(string text, int index, EventHandler? onClick = null); // 可指定排序
    }
}