using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DigitalIdentityApp
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            // Get user input
            string name = txtName.Text;
            string id = txtID.Text;
            string status = cmbCitizen.Text;

            // Create object
            CitizenProfile profile = new CitizenProfile(name, id, status);

            // Show validation result
            lblResult.Text = profile.ValidateID(); ;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string id = txtID.Text;
            string status = cmbCitizen.Text;

            CitizenProfile profile = new CitizenProfile(name, id, status);

            string validation = profile.ValidateID();

            // Display formatted summary (matches your screenshot)
            txtOutput.Text =
                "===== DIGITAL CITIZEN SUMMARY =====\r\n" +
                $"Name: {profile.FullName}\r\n" +
                $"ID Number: {profile.IDNumber}\r\n" +
                $"Age: {profile.Age}\r\n" +
                $"Citizenship: {profile.CitizenshipStatus}\r\n" +
                $"Validation: {validation}\r\n" +
                $"Processed at: Home Affairs Digital Desk\r\n" +
                $"Timestamp: {DateTime.Now}";
        }

       


        
    }
}
