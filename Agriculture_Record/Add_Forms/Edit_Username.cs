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
    public partial class Edit_Username : Form
    {
        private Forms.Users userform;
        MySqlCommand cm;
        MySqlDataReader dr;
        public Edit_Username(Forms.Users form1)
        {
            InitializeComponent();
            this.userform = form1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string validcontact = txtbxcontact.Text;
            const int validNum = 11;

            if (txtbxname.Text == "" || txtbxcontact.Text == "")
            {
                MessageBox.Show("Please fill up the form", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else if (validcontact.Length != validNum)
            {
                MessageBox.Show("Mobile number invalid!", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                string adduser = "UPDATE users SET Name ='" + txtbxname.Text + "',Contact ='" + txtbxcontact.Text + "'  WHERE ID = " + Convert.ToInt32(userform.PrimaryId);
                MessageBox.Show(adduser);
                executeQuery(adduser, "Edit successful", "Edit Fail");
               



               userload();
           

                this.Close();
            }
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
                    userform.dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Contact"].ToString());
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
                    userform.dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Contact"].ToString());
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
                    MessageBox.Show(Mess1, "User Function", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    //MessageBox.Show("Query Not Executed");
                    MessageBox.Show(mess2, "User Function", MessageBoxButtons.OK, MessageBoxIcon.Warning);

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
