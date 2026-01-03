using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04day3_winForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            Button btn = new Button();
            btn.Text = "Click Me";

            btn.Click += new EventHandler(btn_click);
            
            this.Controls.Add(btn);
        }

        private void btn_click(Object sender, EventArgs e)
        {
            MessageBox.Show("hii i am shivam..");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
