using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Agriculture_Record.Forms
{
    public partial class reset_pass : Form
    {
        public reset_pass()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Login.loadform(new Login());
            this.Hide();
        }
        MySqlConnection databaseconnection = new MySqlConnection(Form1.connectstring);
        string randomnum;
        public void getdata()
        {
            try
            {
                databaseconnection.Open();

                string queryCheckUser = "SELECT COUNT(*) FROM users WHERE Name = @UserName";
                MySqlCommand checkUserCommand = new MySqlCommand(queryCheckUser, databaseconnection);
                checkUserCommand.Parameters.AddWithValue("@UserName", txtbxusername.Text);

                int userCount = Convert.ToInt32(checkUserCommand.ExecuteScalar());

                if (userCount > 0)
                {
                    string queryFindEmail = "SELECT Email FROM users WHERE Name = @UserName";
                    MySqlCommand findEmailCommand = new MySqlCommand(queryFindEmail, databaseconnection);
                    findEmailCommand.Parameters.AddWithValue("@UserName", txtbxusername.Text);

                    object result = findEmailCommand.ExecuteScalar();

                    if (result != null)
                    {
                        string to = result.ToString();
                        string subject = "AGRICULTURE PASSWORD CHANGE";
                        Random rand = new Random();
                        randomnum = (rand.Next(99999).ToString());

                        string body = " Your Password verification code is: " + randomnum;

                        SendEmail(to, subject, body);
                    }
                    else
                    {
                        MessageBox.Show("Email not found for the given user name.","Forget Password!",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("User name not found.", "Forget Password!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                databaseconnection.Close();
            }
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (txtbxusername.Text == "")
            {
                MessageBox.Show("Please Fill up the required fields", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {

                getdata();
              
            }
        }

        public void SendEmail(string to, string subject, string body)
        {
            // Sender's email address and password
            string from = "agriculturesystem4@gmail.com";
            string password = "offzvmhwmcpcbcbe";

            // Create a new MailMessage
            MailMessage message = new MailMessage(from, to, subject, body);

            // Create a SmtpClient to send the email
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");

            // Set SMTP port and enable SSL
            smtpClient.Port = 587;
            smtpClient.EnableSsl = true;

            // Provide credentials (email address and password) for the sender
            smtpClient.Credentials = new NetworkCredential(from, password);

            try
            {
                // Send the email
                smtpClient.Send(message);
                MessageBox.Show("Email sent successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void executeQuery(string query)
        {
            try
            {

                MySqlCommand Commanddatabase = new MySqlCommand(query, databaseconnection);

                databaseconnection.Open();


                if (Commanddatabase.ExecuteNonQuery() == 1)
                {
                    //MessageBox.Show("Query Executed");
                    MessageBox.Show("Password Updated successfully", "Password updated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    //MessageBox.Show("Query Not Executed");
                    MessageBox.Show("User does not exist! Please check your username", "Forget Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtbxpass.Clear();
                    txtbxCP.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                databaseconnection.Close();
            }


        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtbxans.Text == "")
                {
                    MessageBox.Show("Please Enter the Code", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }else if (txtbxusername.Text == "")
                {
                    MessageBox.Show("User not found", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {
                    string username1 = "";
                    string password = "";

                    if (txtbxans.Text == randomnum)
                    {
                        panel1.Visible = true;
                        txtbxusername.Enabled = false;
                        txtbxans.Enabled = false;
                        guna2Button2.Enabled = false;
                        guna2Button3.Enabled = false;

                    }
                    else
                    {
                        MessageBox.Show("The Code does not match", "FORGET PASSWORD", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                databaseconnection.Close();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtbxpass.Text == "" || txtbxCP.Text == "")
                {
                    MessageBox.Show("Please Fill up the required fields", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {
                    string username1 = "";
                    string password = "";

                    if (txtbxpass.Text.Trim() == txtbxCP.Text.Trim())
                    {
                        username1 = txtbxusername.Text;
                        password = Cryptography.Encrypt(txtbxpass.Text.ToString());

                        databaseconnection.Close();
                        string updatepass = "UPDATE users SET password='" + password + "'WHERE Name = '" + username1 + "'";
                        executeQuery(updatepass);

                        Login f = new Login();
                        f.Show();

                        this.Close();

                    }
                    else
                    {
                        MessageBox.Show("The Password doesn't match", "FORGET PASSWORD", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                      
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                databaseconnection.Close();
            }
        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2ToggleSwitch1.Checked)
            {
                txtbxpass.UseSystemPasswordChar = false;
                txtbxCP.UseSystemPasswordChar = false;
            }
            else
            {
                txtbxpass.UseSystemPasswordChar = true;
                txtbxCP.UseSystemPasswordChar = true;
            }
        }
    }
}
