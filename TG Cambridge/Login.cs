using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TG_Cambridge
{
    public partial class LoginForm : Form

    {
        MySqlConnection connection = new MySqlConnection("datasource=localhost;port=3306;username=root;password=");
        MySqlCommand command;
        MySqlDataReader mdr;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Any initialization logic can go here
        }

        private void checPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            txtPassword.UseSystemPasswordChar = !checkPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please input both Username and Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                connection.Open();
                string query = "SELECT * FROM loginform.userinfo WHERE Username = @username AND Password = @password;";
                command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@username", txtUsername.Text);
                command.Parameters.AddWithValue("@password", txtPassword.Text);

                mdr = command.ExecuteReader();
                if (mdr.Read())
                {
                    // Login successful
                    DateTime lastLoginTime = DateTime.Now;

                    connection.Close(); // Close current reader and connection before proceeding
                    connection.Open();

                    // Update LastLogin
                    string updateQuery = "UPDATE loginform.userinfo SET LastLogin = @lastLogin WHERE Username = @username;";
                    MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@lastLogin", lastLoginTime);
                    updateCommand.Parameters.AddWithValue("@username", txtUsername.Text);
                    updateCommand.ExecuteNonQuery();

                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();

                    // Open the dashboard
                    dashbform dashboard = new dashbform();
                    dashboard.ShowDialog();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Incorrect Username or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Open the Create Account Form
            this.Hide();
            CreateAccountForm createAccountForm = new CreateAccountForm();
            createAccountForm.ShowDialog();
            this.Show();
        }

        

        

        private void btnguest_Click(object sender, EventArgs e)
        {
            // Open the dashboard directly for guest users
            MessageBox.Show("Guest Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
            dashbform dashboard = new dashbform();
            dashboard.ShowDialog();
            this.Close();
        }
            private void btnClear_Click(object sender, EventArgs e)
            {
                txtUsername.Text = string.Empty; // Clear the username field
                txtPassword.Text = string.Empty; // Clear the password field
            }

        private void linkFpassword_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open the Forgot Password Form
            vfEmail forgotPasswordForm = new vfEmail();
            forgotPasswordForm.ShowDialog();
        }

        private void linkAdmin_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        { 
            // Open the Admin Login Form
            frmAdmin adminLoginForm = new frmAdmin();
            adminLoginForm.ShowDialog();

        }
    }
    }

