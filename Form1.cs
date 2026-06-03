using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;

namespace wintool
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool LockWorkStation();

        public Form1()
        {
            InitializeComponent();
            this.lockButton.Image = CreateLockIcon();
        }

        private Image CreateLockIcon()
        {
            Bitmap bitmap = new Bitmap(64, 64);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);

                using (Pen shacklePen = new Pen(Color.FromArgb(36, 99, 235), 6))
                using (SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(37, 99, 235)))
                using (SolidBrush keyBrush = new SolidBrush(Color.White))
                {
                    shacklePen.StartCap = LineCap.Round;
                    shacklePen.EndCap = LineCap.Round;
                    graphics.DrawArc(shacklePen, 17, 8, 30, 34, 180, 180);
                    using (GraphicsPath bodyPath = CreateRoundedRectanglePath(new Rectangle(12, 28, 40, 34), 8))
                    {
                        graphics.FillPath(bodyBrush, bodyPath);
                    }
                    graphics.FillEllipse(keyBrush, 28, 40, 8, 8);
                    graphics.FillRectangle(keyBrush, 31, 47, 2, 8);
                }
            }

            return bitmap;
        }

        private GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        private void lockButton_Click(object sender, EventArgs e)
        {
            LockWorkStation();
            Environment.Exit(0);
        }
    }
}
