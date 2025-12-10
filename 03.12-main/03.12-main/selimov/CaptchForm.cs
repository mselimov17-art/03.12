using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zakharov
{
    public partial class CaptchForm : Form
    {
        public string Captch { get; private set; }

        public CaptchForm()
        {
            InitializeComponent();
        }

        private void CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void CreateCaptch()
        {
           timer1.Stop();
            string combination = "0987654321";
            Captch = null;
            Random r = new Random();
            for (int i = 0; i < 5; i++)
                Captch += combination[r.Next(combination.Length)];
            LabelCaptch.Text = Captch;
            timer1.Start();
        }

        private void textBoxCaptch_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCaptch.Text == Captch)
                Closw();
        }

        private void Closw()
        {
            throw new NotImplementedException();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptch();
        }
    }
}
