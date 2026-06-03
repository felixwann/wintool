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

namespace wintool
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool LockWorkStation();

        public Form1()
        {
            InitializeComponent();
        }

        private void lockButton_Click(object sender, EventArgs e)
        {
            LockWorkStation();
            Environment.Exit(0);
        }
    }
}
