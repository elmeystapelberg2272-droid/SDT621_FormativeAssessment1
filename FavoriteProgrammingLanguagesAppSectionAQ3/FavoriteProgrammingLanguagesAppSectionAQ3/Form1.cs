using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Elmey Nicolene Stapelberg
// Software Design & Testing with C# 
// SDT621 - Formative Assessment 1 
// Section A - Question 3

namespace FavoriteProgrammingLanguagesAppSectionAQ3
{
    public partial class Form1 : Form
    {
        // Define the placeholder text as a constant
        const string PlaceholderText = "Enter programming language";

        public Form1()
        {
            InitializeComponent();

            // Set all the default languages as per screenshot
            listBox1.Items.AddRange(new object[] { "C#", "Python", "Java", "JavaScript", "Html"});

            // Initialize Placeholder State
            txtLanguageInput.Text = PlaceholderText;
            txtLanguageInput.ForeColor = Color.Gray;

            // Styled Add Button with Hover and Popup effects 
            btnAdd.BackColor = Color.RoyalBlue;
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAdd.Cursor = Cursors.Hand; // Change cursor to hand
            btnAdd.FlatAppearance.BorderSize = 0; // Clean flat look
            btnAdd.FlatAppearance.MouseOverBackColor = Color.CornflowerBlue; // Color when cursor is ON
            btnAdd.FlatAppearance.MouseDownBackColor = Color.Navy; // "Popup" color when CLICKED

            // Styled Remove Button with Hover and Popup effects
            btnRemove.BackColor = Color.Crimson;
            btnRemove.ForeColor = Color.White;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnRemove.Cursor = Cursors.Hand; // Change cursor to hand
            btnRemove.FlatAppearance.BorderSize = 0; // Clean flat look
            btnRemove.FlatAppearance.MouseOverBackColor = Color.IndianRed; // Color when cursor is ON
            btnRemove.FlatAppearance.MouseDownBackColor = Color.DarkRed; // "Popup" color when CLICKED
        }

        // Handle Placeholder logic when user enters the box
        private void txtLanguageInput_Enter(object sender, EventArgs e)
        {
            if (txtLanguageInput.Text == PlaceholderText)
            {
                txtLanguageInput.Text = "";
                txtLanguageInput.ForeColor = Color.Black;
            }
        }

        // Handle Placeholder logic when user leaves the box
        private void txtLanguageInput_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLanguageInput.Text))
            {
                txtLanguageInput.Text = PlaceholderText;
                txtLanguageInput.ForeColor = Color.Gray;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string input = txtLanguageInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input) || input == PlaceholderText)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Please enter a language.";
                return;
            }

            if (listBox1.Items.Contains(input))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = $"'{input}' is already in the list.";
            }
            else
            {
                listBox1.Items.Add(input);
                lblStatus.ForeColor = Color.Black;
                lblStatus.Text = $"Added '{input}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";

                txtLanguageInput.Text = PlaceholderText;
                txtLanguageInput.ForeColor = Color.Gray;
                this.ActiveControl = null;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string removedLanguage = listBox1.SelectedItem.ToString();
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
                lblStatus.ForeColor = Color.DimGray;
                lblStatus.Text = $"Removed '{removedLanguage}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
            }
            else
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Select a language to remove.";
            }
        }

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtLanguageInput_TextChanged(object sender, EventArgs e) { }
        private void lblStatus_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}