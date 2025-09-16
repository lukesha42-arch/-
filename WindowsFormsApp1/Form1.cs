using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDown_Click(object sender, EventArgs e) 
        {
            for (int i = 0; i < this.Controls.Count; i++)
            {
                if(this.Controls[i].Tag != null)
                    if (this.Controls[i].Tag.ToString() == "1")
                        this.Controls[i].Top += 5;
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < this.Controls.Count; i++)
            {
                if (this.Controls[i].Tag != null)
                    if (this.Controls[i].Tag.ToString() == "1")
                        this.Controls[i].Top -= 5;
            }

        }

        private void btnRight_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.Controls.Count; i++)
            {
                if (this.Controls[i].Tag != null)
                    if (this.Controls[i].Tag.ToString() == "1")
                        this.Controls[i].Left += 5;
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.Controls.Count; i++)
            {
                if (this.Controls[i].Tag != null)
                    if (this.Controls[i].Tag.ToString() == "1")
                        this.Controls[i].Left -= 5;
            }
        }
    }
}
