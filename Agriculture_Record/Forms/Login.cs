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


namespace Agriculture_Record.Forms
{
    public partial class Login : Form
    {
        private string userole;
        private int userid;
        public Login()
        {
            InitializeComponent();
        }

        public string getuserole
        {
            get { return userole; }
        }

        public void SetuserID(int value)
        {
            userid = value;
        }

        public void SetRole(string value)
        {
            userole = value;
        }



        private void Login_Load(object sender, EventArgs e)
        {
           

            guna2ShadowForm1.SetShadowForm(this);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (txtbxusername.Text == "" && txtbxpass.Text == "")
            {
                MessageBox.Show("Please input valid Username and Password!", "Login Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
      
                login();
            }
        }

        private void guna2CustomCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2CustomCheckBox1.Checked)
            {
                txtbxpass.UseSystemPasswordChar = false;
            }
            else
            {
                txtbxpass.UseSystemPasswordChar = true;
            }

            
        }
    
        public static void loadform(object Form)
        {
            Form load = Form as Form;
            load.Show();

        }

        public static void loadform2(object Form)
        {
            Form load = Form as Form;

            if (load is Loading loadingForm)
            {
                loadingForm.ShowDialog();
            }
            else
            {
                load.Show();
            }
        }
        private static string rolecheck;
        public static string username;
        public void login()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);

            try
            {

                string Password = "";
                bool IsExist = false;
                dbconnect.Open();
                MySqlCommand cmd = new MySqlCommand("select * from users where Name='" + txtbxusername.Text + "'", dbconnect);
                MySqlDataReader sdr = cmd.ExecuteReader();
                cmd.CommandTimeout = 60;

                if (sdr.Read())
                {
                    userid = sdr.GetInt32(0);
                    Password = sdr.GetString(2);
                    userole = sdr.GetString(4);
                    rolecheck = sdr.GetString(3);

                    IsExist = true;
                }

                if (IsExist)  
                {
                    if (Cryptography.Decrypt(Password).Equals(txtbxpass.Text))
                    {
                        string userdes = txtbxusername.Text;
                        username = userdes.Substring(0, 1).ToUpper() + userdes.Substring(1);

                        //MessageBox.Show(userole);
                        if (userole == "1")
                        {
                            //MessageBox.Show("Welcome Admin: " + username, "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();

                            loadform2(new Loading());

                            loadform2(new Form1(this));

                        }
                        else
                        {
                            //MessageBox.Show("Welcome User: " + username, "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();

                            loadform2(new Loading());

                            loadform2(new Form1(this));

                        }
                    }
                    else
                    {
                        MessageBox.Show("The password you entered is incorrect!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else  
                {
                    MessageBox.Show("Username or password you entered isn’t connected to an account", "ACCOUNT ERROR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                dbconnect.Close();
            }


        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            loadform(new Forms.reset_pass());
            this.Hide();
        }

      

    }
}
