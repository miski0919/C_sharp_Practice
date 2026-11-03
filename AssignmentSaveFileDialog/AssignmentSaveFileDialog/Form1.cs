using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssignmentSaveFileDialog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SaveFileDialog_Click(object sender, EventArgs e)
        {
            StreamWriter Writes;
            DialogResult result;

            saveFileDialog1.FileName = ""; 

            result = saveFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                Writes = File.AppendText(saveFileDialog1.FileName);

                Writes.WriteLine(txtOutput.Text);

                Writes.Close();
            }
            else
            {
                MessageBox.Show("File was not saved");
            }
        }
    }
    }

