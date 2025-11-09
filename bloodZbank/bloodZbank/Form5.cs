using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bloodZbank
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True");
                con.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Recipient VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "' ,'" + textBox5.Text + "' ,'" + textBox6.Text + "' ,'" + textBox7.Text + "','" + textBox8.Text + "','" + textBox9.Text + "')", con);
                cmd.ExecuteNonQuery();


                SqlCommand getIdCmd = new SqlCommand("SELECT SCOPE_IDENTITY()", con);
                int newIdentity = Convert.ToInt32(getIdCmd.ExecuteScalar());

                // Display the identity value
                MessageBox.Show($"New Recipient inserted with ID: {newIdentity}");

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }
    }
}
