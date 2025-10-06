using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MESGnattChart
{
    public class AnimatedSideMenu : ISideMenu
    {
        private readonly Panel panel;
        private readonly System.Windows.Forms.Timer animationTimer;
        private readonly List<Button> buttons = new();
        private bool expanding;

        private const int CollapsedWidth = 10;
        private const int ExpandedWidth = 150;
        private const int AnimationStep = 5;

        public Control Control => panel;

        public AnimatedSideMenu()
        {
            panel = new Panel
            {
                Width = CollapsedWidth,
                Dock = DockStyle.Left,
                BackColor = Color.LightSteelBlue
            };

            panel.MouseEnter += Panel_MouseEnter;
            panel.MouseLeave += Panel_MouseLeave;

            animationTimer = new System.Windows.Forms.Timer
            {
                Interval = 3
            };
            animationTimer.Tick += AnimationTimer_Tick;
        }

        public void AddLabel(string text, EventHandler? handler)
        {
            var label = new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 40,
                Visible = false,
                BackColor = Color.LightBlue
            };
            panel.Controls.Add(label);
            panel.Controls.SetChildIndex(label, 0);

        }

        public void AddButton(string text, EventHandler? onClick = null)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 40,
                Visible = false,
                BackColor = Color.LightBlue
            };

            if (onClick != null)
                btn.Click += onClick;

            panel.Controls.Add(btn);
            panel.Controls.SetChildIndex(btn, 0); // 新按鈕放最上方
            buttons.Add(btn);
        }

        public void AddButton(string text, int index, EventHandler? onClick = null)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(60, 60, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };
            if (onClick != null) btn.Click += onClick;

            panel.Controls.Add(btn);
            index = Math.Max(0, Math.Min(index, panel.Controls.Count - 1));
            panel.Controls.SetChildIndex(btn, index);
            buttons.Add(btn);
        }

        private void Panel_MouseEnter(object? sender, EventArgs e)
        {
            expanding = true;
            animationTimer.Start();
        }

        private void Panel_MouseLeave(object? sender, EventArgs e)
        {
            var pos = panel.PointToClient(Cursor.Position);
            if (pos.X < 0 || pos.X > panel.Width || pos.Y < 0 || pos.Y > panel.Height)
            {
                expanding = false;
                animationTimer.Start();
            }
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            if (expanding)
            {
                if (panel.Width < ExpandedWidth)
                {
                    panel.Width = Math.Min(panel.Width + AnimationStep, ExpandedWidth);

                    if (panel.Width >= 100)
                    {
                        foreach (var btn in buttons)
                            btn.Visible = true;
                    }
                }
                else
                {
                    animationTimer.Stop();
                }
            }
            else
            {
                if (panel.Width > CollapsedWidth)
                {
                    panel.Width = Math.Max(panel.Width - AnimationStep, CollapsedWidth);

                    if (panel.Width <= 100)
                    {
                        foreach (var btn in buttons)
                            btn.Visible = false;
                    }
                }
                else
                {
                    animationTimer.Stop();
                }
            }
        }
    }
}