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

namespace BankAccountManagementSystem
{
    public partial class Form1 : Form

    {

        // Database Connection
        SqlConnection cnn = new SqlConnection(
            "Data Source=DESKTOP-63QLC52\\SQLEXPRESS;Initial Catalog= Bank;Integrated Security=True"
        );
        public Form1()
        {
            InitializeComponent();

            // Load records when Form opens
            LoadAccounts();

            // Display total accounts
            UpdateTotalCount();

            // DataGridView event
            //dataGridView1.CellClick += dataGridView1_CellClick;
        }


        private void LoadAccounts()
        {
            try
            {
                // Soo qaad dhammaan xogta Accounts-ka
                string query = "SELECT * FROM Accounts";

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);

                DataSet ds = new DataSet();

                // Xogta waxaa lagu shuba DataSet
                da.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtAccountName.Text.Trim();
                decimal deposit;

                if (name == "")
                {
                    MessageBox.Show("Please enter account name");
                    return;
                }

                if (!decimal.TryParse(txtDeposit.Text, out deposit) || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }

                cnn.Open();

                string query = @"INSERT INTO Accounts
        (FullName, Deposit, DateOfCreateAccount)
        VALUES
        (@FullName, @Deposit,
        ISNULL(NULLIF(@DateCreated, ''), GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateCreated", txtDateCreated.Text.Trim());

                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Account Saved Successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            LoadAccounts();
            UpdateTotalCount();
            ClearFields();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txtAccountId.Text, out accountID))
                {
                    MessageBox.Show("Please select an account");
                    return;
                }

                string name = txtAccountName.Text.Trim();
                decimal deposit;

                if (name == "")
                {
                    MessageBox.Show("Please enter account name");
                    return;
                }

                if (!decimal.TryParse(txtDeposit.Text, out deposit)
                    || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }

                cnn.Open();
                string query = @"UPDATE Accounts
                SET FullName = @FullName,
                Deposit = @Deposit,
                DateOfCreateAccount = ISNULL(NULLIF(@DateCreated, ''), GETDATE())
                WHERE AccountID = @AccountID";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@AccountID", accountID);
                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateCreated", txtDateCreated.Text.Trim());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Record Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Record Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            LoadAccounts();
            UpdateTotalCount();
            ClearFields();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int accountID;

                if (!int.TryParse(txtAccountId.Text, out accountID))
                {
                    MessageBox.Show("Please select an account");
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (answer == DialogResult.No)
                    return;

                cnn.Open();

                string query = "DELETE FROM Accounts WHERE AccountID = @ID";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ID", accountID);

                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Account Deleted Successfully");
                }
                else
                {
                    MessageBox.Show("Account Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            LoadAccounts();
            UpdateTotalCount();
            ClearFields();
        }
        // 5. CLEAR BUTTON
        private void ClearFields()
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtAccountId.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            txtDateCreated.Clear();
        }

        // 6. Update COUNT
        private void UpdateTotalCount()
        {
            try
            {
                cnn.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, cnn);

                int count = (int)cmd.ExecuteScalar();

                txtTotal.Text = count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }
        }



        //private void btnClear_Click(object sender, EventArgs e)
        //{

        //}


        private void btnTotal_Click(object sender, EventArgs e)
        {
            UpdateTotalCount();
        }


    }
}
      
    


