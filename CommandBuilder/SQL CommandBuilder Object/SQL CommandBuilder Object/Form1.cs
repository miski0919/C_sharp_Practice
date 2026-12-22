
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

namespace SQL_CommandBuilder_Object
{
    public partial class Form1 : Form
    {
        private readonly string conString =
            "Data Source=DESKTOP-63QLC52\\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=true";

        private SqlConnection sqlCon;
        private SqlCommand sqlCmd;
        private SqlDataAdapter sqlDa;

        // SqlCommandBuilder (Disconnected Mode)
        private SqlDataAdapter builderAdapter;
        private SqlCommandBuilder cmdBuilder;
        private DataTable studentTable = new DataTable();

        public Form1()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void ContactForm_Load(object sender, EventArgs e)
        {
            Display();
            LoadWithBuilder();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // INSERT
        private void buttonInsert_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(textBoxStudentID.Text.Trim(), out id))
            {
                MessageBox.Show("Enter a valid Student ID!");
                return;
            }

            using (sqlCon = new SqlConnection(conString))
            {
                string query = @"INSERT INTO Students
                (StudentID, StudentName, Department, Email)
                VALUES (@id, @name, @department, @email)";

                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@id", id);
                    sqlCmd.Parameters.AddWithValue("@name",
                        textBoxStudentName.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@department",
                        textBoxDepartment.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@email",
                        textBoxEmail.Text.Trim());

                    sqlCon.Open();

                    int result = sqlCmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ?
                        "Saved..." : "Error...");
                }
            }

            Display();
            LoadWithBuilder();
        }

        // UPDATE
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(textBoxStudentID.Text.Trim(), out id))
            {
                MessageBox.Show("Enter a valid Student ID!");
                return;
            }

            using (sqlCon = new SqlConnection(conString))
            {
                string query = @"UPDATE Students
                SET StudentName=@name,
                    Department=@department,
                    Email=@email
                WHERE StudentID=@id";

                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@id", id);
                    sqlCmd.Parameters.AddWithValue("@name",
                        textBoxStudentName.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@department",
                        textBoxDepartment.Text.Trim());
                    sqlCmd.Parameters.AddWithValue("@email",
                        textBoxEmail.Text.Trim());

                    sqlCon.Open();

                    int result = sqlCmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ?
                        "Updated..." : "Error...");
                }
            }

            Display();
            LoadWithBuilder();
        }

        // DELETE
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(textBoxStudentID.Text.Trim(), out id))
            {
                MessageBox.Show("Enter a valid Student ID!");
                return;
            }

            using (sqlCon = new SqlConnection(conString))
            {
                string query =
                    "DELETE FROM Students WHERE StudentID=@id";

                using (sqlCmd = new SqlCommand(query, sqlCon))
                {
                    sqlCmd.Parameters.AddWithValue("@id", id);

                    sqlCon.Open();

                    int result = sqlCmd.ExecuteNonQuery();

                    MessageBox.Show(result > 0 ?
                        "Deleted..." : "Error...");
                }
            }

            Display();
            LoadWithBuilder();
        }

        // DISPLAY (DataSet + SqlDataAdapter)
        private void Display()
        {
            using (sqlCon = new SqlConnection(conString))
            {
                DataSet ds = new DataSet();

                sqlDa = new SqlDataAdapter(
                    "SELECT * FROM Students", sqlCon);

                sqlDa.Fill(ds, "Students");

                dataGridViewStudents.DataSource =
                    ds.Tables["Students"];
            }
        }

        // LOAD WITH SQLCOMMAND BUILDER
        private void LoadWithBuilder()
        {
            sqlCon = new SqlConnection(conString);

            builderAdapter = new SqlDataAdapter(
                "SELECT StudentID, StudentName, Department, Email FROM Students",
                sqlCon);

            builderAdapter.MissingSchemaAction =
                MissingSchemaAction.AddWithKey;

            cmdBuilder = new SqlCommandBuilder(builderAdapter);

            studentTable = new DataTable();

            builderAdapter.Fill(studentTable);

            dataGridViewStudents.DataSource = studentTable;
        }

        // SAVE USING SQLCOMMAND BUILDER
        private void buttonSaveBuilder_Click(object sender, EventArgs e)
        {
            if (builderAdapter == null || studentTable == null)
                return;

            try
            {
                builderAdapter.Update(studentTable);

                MessageBox.Show(
                    "Saved via SqlCommandBuilder!",
                    "Student App...",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadWithBuilder();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // DATAGRIDVIEW CELL CLICK
        private void dataGridViewStudents_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBoxStudentID.Text =
                    dataGridViewStudents.Rows[e.RowIndex]
                    .Cells["StudentID"].Value?.ToString();

                textBoxStudentName.Text =
                    dataGridViewStudents.Rows[e.RowIndex]
                    .Cells["StudentName"].Value?.ToString();

                textBoxDepartment.Text =
                    dataGridViewStudents.Rows[e.RowIndex]
                    .Cells["Department"].Value?.ToString();

                textBoxEmail.Text =
                    dataGridViewStudents.Rows[e.RowIndex]
                    .Cells["Email"].Value?.ToString();
            }
        }
    }
}
