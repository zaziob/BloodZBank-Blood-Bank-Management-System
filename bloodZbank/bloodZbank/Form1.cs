using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace bloodZbank
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var newform = new Form2();
            newform.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ControlBox = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
                MessageBox.Show("Enter your username");
            else if (textBox2.Text == "")
                MessageBox.Show("Enter your password");
            else if (textBox3.Text == "")
                MessageBox.Show("Enter your ID");
            else
            {
                try
                {
                    SqlConnection con = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True");
                    con.Open();

                    // Check username
                    SqlCommand userCmd = new SqlCommand("SELECT * FROM UserAuthentication WHERE Username = @username", con);
                    userCmd.Parameters.AddWithValue("@username", textBox1.Text);
                    SqlDataAdapter userDa = new SqlDataAdapter(userCmd);
                    DataTable userDt = new DataTable();
                    userDa.Fill(userDt);

                    // Check password
                    SqlCommand passCmd = new SqlCommand("SELECT * FROM UserAuthentication WHERE YourPassword = @pass", con);
                    passCmd.Parameters.AddWithValue("@pass", textBox2.Text);
                    SqlDataAdapter passDa = new SqlDataAdapter(passCmd);
                    DataTable passDt = new DataTable();
                    passDa.Fill(passDt);

                    // Check EmployeeID
                    SqlCommand idCmd = new SqlCommand("SELECT * FROM UserAuthentication WHERE EmployeeID = @idemp", con);
                    idCmd.Parameters.AddWithValue("@idemp", textBox3.Text);
                    SqlDataAdapter idDa = new SqlDataAdapter(idCmd);
                    DataTable idDt = new DataTable();
                    idDa.Fill(idDt);

                    if (userDt.Rows.Count > 0 && passDt.Rows.Count > 0 && idDt.Rows.Count > 0)
                    {
                        MessageBox.Show("Login successful");
                        this.Hide();
                        var newform = new Form3();
                        newform.Username = textBox1.Text;
                        newform.Show();
                    }
                    else
                    {
                        if (userDt.Rows.Count == 0)
                        {
                            MessageBox.Show("Invalid username");
                        }
                        else if (passDt.Rows.Count == 0)
                        {
                            MessageBox.Show("Invalid password");
                        }
                        else if (idDt.Rows.Count == 0)
                        {
                            MessageBox.Show("Invalid Employee ID");
                        }
                    }
                    con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
