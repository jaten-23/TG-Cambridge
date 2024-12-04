using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace TG_Cambridge
{
    public partial class CreateAccountForm : Form
    {
        // Database connection string
        MySqlConnection connection = new MySqlConnection("datasource=localhost;port=3306;username=root;password=;database=loginform");

        public CreateAccountForm()
        {
            InitializeComponent();
        }

        // Registration logic
        private void button1_Click(object sender, EventArgs e)
        {
            // Validate email format
            if (!txtEmail.Text.Contains('@') || !txtEmail.Text.Contains('.'))
            {
                MessageBox.Show("Please Enter A Valid Email", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate matching passwords
            if (txtPassword.Text != txtCPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate required fields
            if (string.IsNullOrEmpty(txtFName.Text) || string.IsNullOrEmpty(txtLName.Text) ||
                string.IsNullOrEmpty(cboGender.Text) || string.IsNullOrEmpty(txtEmail.Text) ||
                string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text) ||
                string.IsNullOrEmpty(txtCPassword.Text) || string.IsNullOrEmpty(txtAddress.Text) ||
                string.IsNullOrEmpty(txtPostcode.Text) || string.IsNullOrEmpty(txtCity.Text))
            {
                MessageBox.Show("Please fill out all the required information!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // SQL Insert Query (ID is auto-incremented)
            string iquery = "INSERT INTO userinfo (FirstName, LastName, Gender, Birthday, Email, Username, Password, Address, Postcode, City) " +
                            "VALUES (@FirstName, @LastName, @Gender, @Birthday, @Email, @Username, @Password, @Address, @Postcode, @City)";

            try
            {
                // Open the database connection
                connection.Open();

                using (var command = new MySqlCommand(iquery, connection))
                {
                    // Set parameter values
                    command.Parameters.AddWithValue("@FirstName", txtFName.Text);
                    command.Parameters.AddWithValue("@LastName", txtLName.Text);
                    command.Parameters.AddWithValue("@Gender", cboGender.Text);
                    command.Parameters.AddWithValue("@Birthday", dateTimePicker1.Value.Date);
                    command.Parameters.AddWithValue("@Email", txtEmail.Text);
                    command.Parameters.AddWithValue("@Username", txtUsername.Text);
                    command.Parameters.AddWithValue("@Password", txtPassword.Text);  // Consider hashing for production
                    command.Parameters.AddWithValue("@Address", txtAddress.Text);
                    command.Parameters.AddWithValue("@Postcode", txtPostcode.Text);
                    command.Parameters.AddWithValue("@City", txtCity.Text);

                    // Execute the query
                    command.ExecuteNonQuery();
                }

                // Show success message
                MessageBox.Show("Account successfully created!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                // Show error message in case of database errors
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Close the connection
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        // Logic for the Login button
        private void btnBlogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Hide the current form
                this.Hide();

                // Open the LoginForm
                LoginForm frm4 = new LoginForm();
                frm4.ShowDialog();
            }
            catch (Exception ex)
            {
                // Show any errors that occur
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Populate gender ComboBox
        private void CreateAccountForm_Load(object sender, EventArgs e)
        {
            cboGender.Items.Add("Female");
            cboGender.Items.Add("Male");
        }

        // Unused event handlers (remove if unnecessary)
        private void cboGender_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtFname_TextChanged(object sender, EventArgs e) { }
    }
}
