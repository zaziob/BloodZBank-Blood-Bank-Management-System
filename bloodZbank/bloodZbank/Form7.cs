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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace bloodZbank
{
    public partial class Form7 : Form
    {
        SqlConnection sqlConnection = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True");
        public Form7()
        {
            InitializeComponent();
        }
        public static int donorAge;
        public static string donorGender;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {   
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True");
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO BloodTest VALUES ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "' ,'" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox8.Text + "')", con);
                cmd.ExecuteNonQuery();
                SqlCommand getIdCmd = new SqlCommand("SELECT SCOPE_IDENTITY()", con);
                int newIdentity = Convert.ToInt32(getIdCmd.ExecuteScalar());

                // Display the identity value
                MessageBox.Show($"New Test inserted with ID: {newIdentity}");
                con.Close();
                CheckConditionsAndSetRadioButton();
                UpdateIsTested();
                if (radioButton1.Checked == true)
                {
                    UpdateIsSucc();
                    AddToBloodInventory();
                }
                else
                {
                    MessageBox.Show("DONATION NOT SUCC");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex);
            }

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form7_Load(object sender, EventArgs e)
        {

            radioButton1.AutoCheck = false;
        }
        private void CheckConditionsAndSetRadioButton()
        {
            int count = 0;
            radioButton1.Checked = false;
            try
            {
                int donationIdToCheck = int.Parse(textBox1.Text);

                // Open the connection
                sqlConnection.Open();
                string query = "SELECT d.Age, d.Gender FROM BloodDonation bd " +
                           "JOIN Donor d ON bd.DonorID = d.DonorID AND bd.BloodType = d.BloodType " +
                           "WHERE bd.DonationID = @DonationID";

                using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@DonationID", donationIdToCheck);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            donorAge = Convert.ToInt32(reader["Age"]);
                            donorGender = reader["Gender"].ToString();
                        }

                    }
                }
                // Create SQL command to retrieve HemoglobinLevel and GlucoseLevel based on TestId
                string sqlQuery = "SELECT Hemoglobin,GlucoseLevel,LDLCholesterol,HDLCholesterol,TotalCholesterol,Triglycerides FROM BloodTest WHERE DonationID = @donId";
                using (SqlCommand sqlCommand = new SqlCommand(sqlQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@donId", donationIdToCheck);

                    // Execute the command and read the values
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Read HemoglobinLevel and GlucoseLevel from the table
                            double hemoglobinLevel = Convert.ToDouble(reader["Hemoglobin"]);
                            double glucoseLevel = Convert.ToDouble(reader["GlucoseLevel"]);
                            double ldlLevel = Convert.ToDouble(reader["LDLCholesterol"]);
                            double hdlLevel = Convert.ToDouble(reader["HDLCholesterol"]);
                            double trigLevel = Convert.ToDouble(reader["Triglycerides"]);
                            double totalCholesterol = Convert.ToDouble(reader["TotalCholesterol"]);




                            if (donorGender == "FEMALE")
                            {
                                if (donorAge < 45 && hemoglobinLevel >= 12.1 && hemoglobinLevel <= 15.1)
                                {
                                    count++;
                                }
                                else if (donorAge >= 45 && hemoglobinLevel >= 11.7 && hemoglobinLevel <= 13.8)
                                {
                                    count++;
                                }

                            }
                            else if (donorGender == "MALE")
                            {
                                if (donorAge < 45 && hemoglobinLevel >= 13.6 && hemoglobinLevel <= 17.7)
                                {
                                    count++;
                                }
                                else if (donorAge >= 45 && hemoglobinLevel >= 12.4 && hemoglobinLevel <= 14.9)
                                {
                                    count++;
                                }

                            }
                            // Check conditions for glucose level
                            if (glucoseLevel >= 315)
                            {
                                // Dangerous high

                            }
                            else if (glucoseLevel >= 215 && glucoseLevel < 315)
                            {
                                // High

                            }
                            else if (glucoseLevel >= 100 && glucoseLevel < 215)
                            {
                                // Borderline
                                count++;
                            }
                            else if (glucoseLevel >= 70 && glucoseLevel < 100)
                            {
                                // Normal
                                count++;
                            }
                            else if (glucoseLevel < 70)
                            {
                                // Low

                            }

                            // Check conditions for total cholesterol
                            if (totalCholesterol < 200)
                            {
                                // Desirable
                                count++;
                            }
                            else if (totalCholesterol >= 200 && totalCholesterol <= 239)
                            {
                                // Borderline 
                                count++;
                            }
                            else if (totalCholesterol >= 240)
                            {
                                // High

                            }
                            // Check conditions for triglycerides
                            if (trigLevel < 200)
                            {
                                // Desirable
                                count++;

                            }
                            else if (trigLevel >= 200 && trigLevel <= 339)
                            {
                                // Borderline
                                count++;
                            }
                            else if (trigLevel >= 400)
                            {
                                // High

                            }

                            // Check conditions for LDL cholesterol
                            if (ldlLevel < 130)
                            {
                                // Desirable
                                count++;
                            }
                            else if (ldlLevel >= 130 && ldlLevel <= 159)
                            {
                                // Borderline 
                                count++;
                            }
                            else if (ldlLevel >= 160)
                            {
                                // High

                            }

                            // Check conditions for HDL cholesterol
                            if (hdlLevel > 50)
                            {
                                // Desirable
                                count++;
                            }
                            else if (hdlLevel >= 40 && hdlLevel <= 49)
                            {
                                // Borderline 
                                count++;
                            }
                            else if (hdlLevel < 40)
                            {
                                // High

                            }

                            if (count == 6)
                            {
                                radioButton1.Checked = true;

                            }


                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // Close the connection
                sqlConnection.Close();
            }
        }
         private void UpdateIsTested()
        {
            try
            {
                int donationIdToUpdate = int.Parse(textBox1.Text);
                // Validate and parse the DonationID from the TextBox
               
                    using (SqlConnection sqlConnection = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True"))
                    {
                        sqlConnection.Open();

                        // Update query - replace TableName and ColumnName with your actual table and column names
                        string updateQuery = "UPDATE BloodDonation SET IsTested = @NewValue WHERE DonationID = @DonationID";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, sqlConnection))
                        {
                            // Replace YourColumnName and NewValue with your actual column name and the new value you want to set
                            cmd.Parameters.AddWithValue("@NewValue", 1);
                            cmd.Parameters.AddWithValue("@DonationID", donationIdToUpdate);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Update successful.");
                            }
                            else
                            {
                                MessageBox.Show("No rows updated. DonationID not found.");
                            }
                        }

                        sqlConnection.Close();
                    }
                
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateIsSucc()
        {
            try
            {
                int donationIdToUpdate = int.Parse(textBox1.Text);
                // Validate and parse the DonationID from the TextBox

                using (SqlConnection sqlConnection = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True"))
                {
                    sqlConnection.Open();

                    // Update query - replace TableName and ColumnName with your actual table and column names
                    string updateQuery = "UPDATE BloodDonation SET IsSuccessful = @NewValue WHERE DonationID = @DonationID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, sqlConnection))
                    {
                        // Replace YourColumnName and NewValue with your actual column name and the new value you want to set
                        cmd.Parameters.AddWithValue("@NewValue", 1);
                        cmd.Parameters.AddWithValue("@DonationID", donationIdToUpdate);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Donation successful.");
                        }
                      
                    }

                    sqlConnection.Close();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void AddToBloodInventory()
        {
            if (int.TryParse(textBox1.Text, out int donationID))
            {
                using (SqlConnection connection = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True"))
                {
                    if (connection.State == ConnectionState.Closed)
                    {
                        connection.Open();
                    }

                    // Retrieve DonationDate and BloodType based on DonationID
                    string query = "SELECT DonationDate, BloodType FROM BloodDonation WHERE DonationID = @DonationID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DonationID", donationID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DateTime donationDate = reader.GetDateTime(0);
                                string bloodType = reader.GetString(1);
                                
                                // Close the DataReader before executing another command
                                reader.Close();


                                // Calculate expiry date as donation date + 42 days
                                DateTime expiryDate = donationDate.AddDays(42);

                                // Determine storage location based on blood type
                                string storageLocation = GetStorageLocation(bloodType);

                                // Insert into BloodInventory table
                                string insertQuery = "INSERT INTO BloodInventory (DonationID, ExpiryDate, StorageLocation) VALUES (@DonationID, @ExpiryDate, @StorageLocation)";

                                using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@DonationID", donationID);
                                    insertCommand.Parameters.AddWithValue("@ExpiryDate", expiryDate);
                                    insertCommand.Parameters.AddWithValue("@StorageLocation", storageLocation);

                                    insertCommand.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                Console.WriteLine("Donation not found for DonationID: " + donationID);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid DonationID. Please enter a valid integer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private string GetStorageLocation(string bloodType)
        {
            switch (bloodType)
            {
                case "A+":
                case "A-":
                    return "Block A";
                case "B+":
                case "B-":
                    return "Block B";
                // Add more cases as needed
                default:
                    return "Unknown";
            }
        }
    }
}

