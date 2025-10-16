using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MESGnattChart
{
        public class AnimatedSideMenu : ISideMenu
        {
            private bool expanding = false;
            private bool isAnimating = false;
            private System.Windows.Forms.Timer animationTimer;
            private System.Windows.Forms.Timer mouseLeaveCheckTimer;
            private Panel panel;
            private List<Button> buttons = new();
            private const int CollapsedWidth = 10;
            private const int ExpandedWidth = 200;
            private const int AnimationStep = 10;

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

                animationTimer = new System.Windows.Forms.Timer { Interval = 15 };
                animationTimer.Tick += AnimationTimer_Tick;

                mouseLeaveCheckTimer = new System.Windows.Forms.Timer { Interval = 300 };
                mouseLeaveCheckTimer.Tick += MouseLeaveCheckTimer_Tick;
            }

            public Control GetPanel() => panel;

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

                btn.MouseEnter += Panel_MouseEnter;
                btn.MouseLeave += Panel_MouseLeave;

                if (onClick != null)
                    btn.Click += onClick;

                panel.Controls.Add(btn);
                panel.Controls.SetChildIndex(btn, 0);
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
                if (!expanding)
                {
                    expanding = true;
                    StartAnimation();
                }
            }

            private void Panel_MouseLeave(object? sender, EventArgs e)
            {
                // 啟動延遲檢查
                mouseLeaveCheckTimer.Start();
            }

            private void MouseLeaveCheckTimer_Tick(object? sender, EventArgs e)
            {
                var mousePos = Cursor.Position;
                var insidePanel = panel.Bounds.Contains(panel.PointToClient(mousePos));

                bool insideAnyButton = buttons.Any(btn =>
                    btn.Bounds.Contains(btn.PointToClient(mousePos)));

                if (!insidePanel && !insideAnyButton)
                {
                    expanding = false;
                    StartAnimation();
                }

                mouseLeaveCheckTimer.Stop();
            }

            private void StartAnimation()
            {
                if (!isAnimating)
                {
                    isAnimating = true;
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
                            foreach (var btn in buttons)
                                btn.Visible = true;
                    }
                    else
                    {
                        animationTimer.Stop();
                        isAnimating = false;
                    }
                }
                else
                {
                    if (panel.Width > CollapsedWidth)
                    {
                        panel.Width = Math.Max(panel.Width - AnimationStep, CollapsedWidth);
                        if (panel.Width <= 100)
                            foreach (var btn in buttons)
                                btn.Visible = false;
                    }
                    else
                    {
                        animationTimer.Stop();
                        isAnimating = false;
                    }
                }
            }
        }
}
