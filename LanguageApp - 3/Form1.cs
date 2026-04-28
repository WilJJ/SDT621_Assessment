using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LanguageApp___3
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Remove extra spaces from user input
            string language = txtLanguage.Text.Trim();

            // Check if textbox is empty or contains placeholder text
            if (string.IsNullOrEmpty(language) || language == "Enter programming language")
            {
                MessageBox.Show("Please enter a programming language.");
                return; // Stop code if invalid
            }

            // Check if language already exists in ListBox
            if (lstLanguages.Items.Contains(language))
            {
                MessageBox.Show("Language already exists.");
                return; // Prevent duplicate entries
            }

            // Add the new language to the ListBox
            lstLanguages.Items.Add(language);

            // Display confirmation with date and time
            lblStatus.Text = $"Added '{language}' at {DateTime.Now}";

            // Clear textbox after adding
            txtLanguage.Clear();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Check if user selected an item
            if (lstLanguages.SelectedItem != null)
            {
                // Store selected language before removing
                string removedLanguage = lstLanguages.SelectedItem.ToString();

                // Remove selected item from ListBox
                lstLanguages.Items.Remove(lstLanguages.SelectedItem);

                // Show removal message with date and time
                lblStatus.Text = $"Removed '{removedLanguage}' at {DateTime.Now}";
            }
            else
            {
                // Error message if no item selected
                MessageBox.Show("Please select a language to remove.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
