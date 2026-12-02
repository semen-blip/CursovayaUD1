using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace AutoserviceDB
{
    public class RoundedButton : Button
    {
        public int BorderRadius { get; set; } = 15;

        public RoundedButton()
        {
            this.SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.FromArgb(255, 126, 0);
            this.ForeColor = Color.White;
            this.Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pevent.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color parentColor = this.Parent != null ? this.Parent.BackColor : Color.FromArgb(25, 25, 25);
            using (SolidBrush bgBrush = new SolidBrush(parentColor))
            {
                pevent.Graphics.FillRectangle(bgBrush, this.ClientRectangle);
            }

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(0, 0, BorderRadius, BorderRadius, 180, 90);
            path.AddArc(this.Width - BorderRadius, 0, BorderRadius, BorderRadius, 270, 90);
            path.AddArc(this.Width - BorderRadius, this.Height - BorderRadius, BorderRadius, BorderRadius, 0, 90);
            path.AddArc(0, this.Height - BorderRadius, BorderRadius, BorderRadius, 90, 90);
            path.CloseFigure();

            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                pevent.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(pevent.Graphics, this.Text, this.Font, this.ClientRectangle, this.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
