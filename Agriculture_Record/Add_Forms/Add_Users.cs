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

namespace Agriculture_Record.Add_Forms
{
    public partial class Add_Users : Form
    {

        private Forms.Users userform;
        MySqlCommand cm;
        MySqlDataReader dr;
        public Add_Users(Forms.Users form1)
        {
            InitializeComponent();
            this.userform = form1;
        }
        public void adminload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {
                userform.dataGridView1.Rows.Clear();
                dbconnect.Open();


                cm = new MySqlCommand("SELECT * FROM users WHERE user_role = 1", dbconnect);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    userform.dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Email"].ToString());
                }

                userform.dataGridView1.Columns["btndel"].Visible = false;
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


        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {
                userform.dataGridView1.Rows.Clear();
                dbconnect.Open();

                cm = new MySqlCommand("SELECT * FROM users WHERE user_role = 2", dbconnect);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    userform.dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Email"].ToString());
                }

                userform.dataGridView1.Columns["btndel"].Visible = false;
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
        private void Add_Users_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string validcontact = txtbxcontact.Text;
            if (Userole.Text == "USER")
            {
                userole = "USER";
                userform.comboBox1.Text = "SHOW USERS";

                userload();
            }

            if (txtbxname.Text == "" || txtbxpass1.Text == "" || txtbxcontact.Text == "")
            {
                MessageBox.Show("User adding Failed please Fill up the Form!", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                string contact = txtbxcontact.Text;
                if (txtbxpass1.Text.Trim() == txtbxpass2.Text.Trim())
                {
                    if (userole == "ADMIN")
                    {
                        int count = 0;
                        foreach (DataGridViewRow r in userform.dataGridView1.Rows)
                        {
                            count++;
                        }

                        if (count >= 3)
                        {
                            MessageBox.Show("The Admin Role is only allowed to up to 3 accounts only", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            try
                            {

                                string UserName = txtbxname.Text;
                                string Password = Cryptography.Encrypt(txtbxpass1.Text.ToString());

                                dbconnect.Open();
                                MySqlCommand insert = new MySqlCommand("INSERT INTO users (Name, Password, Email, user_role) VALUES (@Name, @Password, @Contact, @UserRole)", dbconnect);
                                insert.Parameters.AddWithValue("@Name", UserName);
                                insert.Parameters.AddWithValue("@Password", Password);
                                insert.Parameters.AddWithValue("@Contact", contact);
                                insert.Parameters.AddWithValue("@UserRole", "1"); insert.ExecuteNonQuery();

                                dbconnect.Close();
                                MessageBox.Show("User inserted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                adminload();

                              
                                this.Close();


                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }

                    }
                    else if (userole == "USER")
                    {
                        userload();
                        string UserName = txtbxname.Text;
                        string Password = Cryptography.Encrypt(txtbxpass1.Text.ToString());
                  
                        dbconnect.Open();
                        MySqlCommand insert = new MySqlCommand("INSERT INTO users (Name, Password, Email, user_role) VALUES (@Name, @Password, @Contact, @UserRole)", dbconnect);
                        insert.Parameters.AddWithValue("@Name", UserName);
                        insert.Parameters.AddWithValue("@Password", Password);
                        insert.Parameters.AddWithValue("@Contact", contact);
                        insert.Parameters.AddWithValue("@UserRole", "2"); insert.ExecuteNonQuery();
                        dbconnect.Close();
                        MessageBox.Show("User inserted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        userload();

                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("The Password is not the same", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2ToggleSwitch1.Checked)
            {
                txtbxpass1.UseSystemPasswordChar = false;
                txtbxpass2.UseSystemPasswordChar = false;
            }
            else
            {
                txtbxpass1.UseSystemPasswordChar = true;
                txtbxpass2.UseSystemPasswordChar = true;
            }
        }
        string userole;
        private void Userole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Userole.Text == "ADMIN")
            {
                userole = "ADMIN";
                userform.comboBox1.Text = "SHOW ADMINS";
                adminload();
            }
            else if (Userole.Text == "USER")
            {
                userole = "USER";
                userform.comboBox1.Text = "SHOW USERS";

                userload();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (txtbxname.Text == "" || txtbxcontact.Text == "")
            {
                MessageBox.Show("Please fill up the form", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                string adduser = "UPDATE users SET Name ='" + txtbxname.Text + "',Email ='" + txtbxcontact.Text + "'  WHERE ID = " + Convert.ToInt32(userform.PrimaryId);

                executeQuery(adduser, "Edit successful", "Edit Message");
                loadrecord();

                this.Close();
            }
        }

        public void loadrecord()
        {
            if (Userole.Text == "ADMIN")
            {

                userform.comboBox1.Text = "SHOW ADMINS";
                adminload();
            }
            else if (Userole.Text == "USER")
            {
                userform.comboBox1.Text = "SHOW USERS";

                userload();
            }
        }



        MySqlConnection databaseconnection = new MySqlConnection(Form1.connectstring);

        public void executeQuery(string query, string Mess1, string mess2)
        {
            try
            {

                MySqlCommand Commanddatabase = new MySqlCommand(query, databaseconnection);

                databaseconnection.Open();

                if (Commanddatabase.ExecuteNonQuery() == 1)
                {
                    //MessageBox.Show("Query Executed");
                    MessageBox.Show(Mess1, "Member Function", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    //MessageBox.Show("Query Not Executed");
                    MessageBox.Show(mess2, "Member Function", MessageBoxButtons.OK, MessageBoxIcon.Warning);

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
      
    }
}
