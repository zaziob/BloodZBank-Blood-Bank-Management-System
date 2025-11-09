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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace bloodZbank
{
    public partial class Form8 : Form
    {

        public Form8()
        {
            InitializeComponent();
        }



        private void Form8_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int recipientIdToCheck;
            int transfusedQuantityToCheck;

            if (int.TryParse(textBox1.Text, out recipientIdToCheck) && int.TryParse(textBox2.Text, out transfusedQuantityToCheck))
            {
                CheckStockAndTransfusion(recipientIdToCheck, transfusedQuantityToCheck);
            }
            else
            {
                MessageBox.Show("Invalid RecipientID ");
            }

        }
        private void CheckStockAndTransfusion(int recipientId, int transfusedQuantity)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection("Data Source=LAPTOP-520VVTVO\\SQLEXPRESS;Initial Catalog=bloodZbank;Integrated Security=True"))
                {
                    sqlConnection.Open();

                    // Retrieve BloodType based on RecipientID
                    string query = "SELECT r.BloodType " +
                                   "FROM Recipient r " +
                                   "WHERE r.RecipientID = @RecipientID";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@RecipientID", recipientId);

                        string bloodType = cmd.ExecuteScalar()?.ToString();

                        if (!string.IsNullOrEmpty(bloodType))
                        {
                            // Check stock for the given blood type
                            string stockQuery = "SELECT SUM(bd.Quantity) AS TotalStock " +
                                                "FROM BloodDonation bd " +
                                                "WHERE bd.BloodType = @BloodType AND bd.IsTested = 1 AND bd.IsSuccessful = 1";

                            using (SqlCommand stockCmd = new SqlCommand(stockQuery, sqlConnection))
                            {
                                stockCmd.Parameters.AddWithValue("@BloodType", bloodType);

                                object totalStockObj = stockCmd.ExecuteScalar();
                                

                                if (totalStockObj != DBNull.Value)
                                {
                                    int totalStock = Convert.ToInt32(totalStockObj);
                                    int enteredTransfusedQuantity = transfusedQuantity;

                                    // Compare entered transfused quantity with available stock
                                    if (enteredTransfusedQuantity <= totalStock)
                                    {
                                        // Calculate the amount paid (assuming $200 per unit)
                                        decimal unitPrice = 200.00M;
                                        decimal amountPaid = enteredTransfusedQuantity * unitPrice;

                                        // Update BloodTransaction table
                                        string updateQuery = "INSERT INTO BloodTransaction (RecipientID, AmountPaid, PaymentDate, QuantityToBeTransfused, IsSuccessful) " +
                                                             "VALUES (@RecipientID, @AmountPaid, GETDATE(), @QuantityToBeTransfused, 1)";

                                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, sqlConnection))
                                        {
                                            updateCmd.Parameters.AddWithValue("@RecipientID", recipientId);
                                            updateCmd.Parameters.AddWithValue("@AmountPaid", amountPaid);
                                            updateCmd.Parameters.AddWithValue("@QuantityToBeTransfused", enteredTransfusedQuantity);

                                            updateCmd.ExecuteNonQuery();
                                        }

                                        MessageBox.Show($"Blood Type: {bloodType}\nTotal Stock: {totalStock}\nEntered Transfused Quantity: {enteredTransfusedQuantity}\nTHE TRANSACTION IS SUCC.");
                                    }
                                    else
                                    {
                                        // Update BloodTransaction table with unsuccessful transaction
                                        string updateQuery = "INSERT INTO BloodTransaction (RecipientID, AmountPaid, PaymentDate, QuantityToBeTransfused, IsSuccessful) " +
                                                             "VALUES (@RecipientID, 0, GETDATE(), @QuantityToBeTransfused, 0)";

                                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, sqlConnection))
                                        {
                                            updateCmd.Parameters.AddWithValue("@RecipientID", recipientId);
                                            updateCmd.Parameters.AddWithValue("@QuantityToBeTransfused", enteredTransfusedQuantity);

                                            updateCmd.ExecuteNonQuery();
                                        }

                                        MessageBox.Show($"Blood Type: {bloodType}\nTotal Stock: {totalStock}\nEntered Transfused Quantity: {enteredTransfusedQuantity}\nTHE TRANSACTION IS NOT SUCC.");
                                    }
                                }
                                else
                                {
                                   
                                    int enteredTransfusedQuantity = transfusedQuantity;
                                    // Update BloodTransaction table with unsuccessful transaction
                                    string updateQuery = "INSERT INTO BloodTransaction (RecipientID, AmountPaid, PaymentDate, QuantityToBeTransfused, IsSuccessful) " +
                                                         "VALUES (@RecipientID, 0, GETDATE(), @QuantityToBeTransfused, 0)";

                                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, sqlConnection))
                                    {
                                        updateCmd.Parameters.AddWithValue("@RecipientID", recipientId);
                                        updateCmd.Parameters.AddWithValue("@QuantityToBeTransfused", enteredTransfusedQuantity);

                                        updateCmd.ExecuteNonQuery();
                                    }
                                    MessageBox.Show("Blood type not found in stock.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Recipient with ID {recipientId} not found.");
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


    }
}
