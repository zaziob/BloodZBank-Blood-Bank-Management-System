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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try{
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True");


                con.Open();

                SqlCommand cmd = new SqlCommand("INSERT INTO Employee (EmployeeID, Firstname, Lastname, MotherName, FatherName, Age, Gender, ContactNumber, Email)VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "' ,'" + textBox5.Text + "' ,'" + textBox6.Text + "' ,'" + textBox7.Text + "' ,'" + textBox8.Text + "' , '" + textBox9.Text + "')", con);
                cmd.ExecuteNonQuery();
                SqlCommand cmd1 = new SqlCommand("INSERT INTO UserAuthentication (Username, YourPassword, EmployeeID)VALUES ('" + textBox10.Text + "','" + textBox11.Text + "','" + textBox1.Text + "')", con);
                cmd1.ExecuteNonQuery();
                MessageBox.Show("Inserted");

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
