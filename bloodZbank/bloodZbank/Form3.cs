using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace bloodZbank
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        public string Username { get; set; }
        private void Form3_Load(object sender, EventArgs e)
        {
            label1.Text = "Welcome, " + Username + "!";
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var newform = new Form4();
            newform.Show();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            var newform = new Form5();
            newform.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            var newform = new Form6();
            newform.Show();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            var newform = new Form8();
            newform.Show();

        }
    }

    }

