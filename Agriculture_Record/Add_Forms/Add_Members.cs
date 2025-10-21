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
    public partial class Add_Members : Form
    {
        MySqlCommand cm;
        MySqlDataReader dr;
        private Forms.Members memberform;

        public Add_Members(Forms.Members form1)
        {
            InitializeComponent();
            this.memberform = form1;
            guna2DateTimePicker1.Value = DateTime.Today;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtbxlname.Text == "" || txtbxfname.Text == "" || txtbxmname.Text == "" || addressbrg.Text == "" || addressmun.Text == "" || addresspro.Text == "" || farmbr.Text == "" || farmmuni.Text == "" || farmmuni.Text == "")
                {
                    MessageBox.Show("Please fill up the form", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    

                    DateTime selectedDate = guna2DateTimePicker1.Value;

                    string formattedDate = selectedDate.ToString("yyyy-MM-dd");

                    string middleintial = txtbxmname.Text.ToUpper();
                    string adduser = "INSERT INTO members(Last_Name,First_Name,Middle_Name,Address_brgy,Address_Muni,Address_Prov,Farm_brgy,Farm_Muni,Farm_Prov,Date_Registered,Land_acers,Seed_1,Seed_2,Fertilizer_1,Fertilizer_2) VALUES('" + txtbxlname.Text + "','" +txtbxfname.Text + "','" + middleintial + "','" +addressbrg.Text+ "','" + addressmun.Text + "','" +addresspro.Text+ "','" + farmbr.Text + "','"+farmmuni.Text+ "','"+farmprp.Text+ "','" + formattedDate + "','" + guna2TextBox1.Text +"','" + "0" + "','" + "0" + "','" + "0" + "','" + "0" + "')";

                    executeQuery(adduser, "Adding Member successful", "Adding Member successful Fail");
                    loadrecord();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

        public void loadrecord()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {
                memberform.dataGridView1.Rows.Clear();
                dbconnect.Open();
                cm = new MySqlCommand("SELECT * FROM members", dbconnect);
                dr = cm.ExecuteReader();

                while (dr.Read())
                {
                    string id = dr["ID"].ToString();

                    string lname = dr["Last_Name"].ToString();
                    string fname = dr["First_Name"].ToString();
                    string mname = dr["Middle_Name"].ToString();

                    string address1 = dr["Address_brgy"].ToString();
                    string address2 = dr["Address_Muni"].ToString();
                    string address3 = dr["Address_Prov"].ToString();

                    string farm_loc1 = dr["Farm_brgy"].ToString();
                    string farm_loc2 = dr["Farm_Muni"].ToString();

                    string farm_loc3 = dr["Farm_Prov"].ToString();
                    string land = dr["Land_acers"].ToString();


                    int seed1Value = Convert.ToInt32(dr["Seed_1"]);
                    int seed2Value = Convert.ToInt32(dr["Seed_2"]);

                    int fert1Value = Convert.ToInt32(dr["Fertilizer_1"]);
                    int fert2Value = Convert.ToInt32(dr["Fertilizer_2"]);

                    DataGridViewRow row = new DataGridViewRow();

                    string fullname = lname +", "+fname +", "+ mname+".";
                    string fulladdress = address1 +", " +address2 +", " +address3;
                    string fullfarm = farm_loc1 +", " +farm_loc2 +", " +farm_loc3;


                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = id });
                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = fullname });
                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = fulladdress });
                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = fullfarm });

                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = DateTime.Parse(dr["Date_Registered"].ToString()).ToShortDateString() });
                    row.Cells.Add(new DataGridViewTextBoxCell() { Value = land });

                    DataGridViewCheckBoxCell checkbox1Cell = new DataGridViewCheckBoxCell();
                    checkbox1Cell.Value = seed1Value == 1;
                    row.Cells.Add(checkbox1Cell);

                    DataGridViewCheckBoxCell checkbox2Cell = new DataGridViewCheckBoxCell();
                    checkbox2Cell.Value = seed2Value == 1;
                    row.Cells.Add(checkbox2Cell);

                    DataGridViewCheckBoxCell checkbox3Cell = new DataGridViewCheckBoxCell();
                    checkbox3Cell.Value = fert1Value == 1;
                    row.Cells.Add(checkbox3Cell);

                    DataGridViewCheckBoxCell checkbox4Cell = new DataGridViewCheckBoxCell();
                    checkbox4Cell.Value = fert2Value == 1;
                    row.Cells.Add(checkbox4Cell);


                    memberform.dataGridView1.Rows.Add(row);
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

        private void Add_Members_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (txtbxlname.Text == "" || txtbxfname.Text == "" || txtbxmname.Text == "" || addressbrg.Text == "" || addressmun.Text == "" || addresspro.Text == "" || farmbr.Text == "" || farmmuni.Text == "" || farmmuni.Text == "")
            {
                MessageBox.Show("Please fill up the form", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                string adduser = "UPDATE members SET Last_Name ='" + txtbxlname.Text + "',First_Name ='"+txtbxfname.Text+ "',Middle_Name ='" +txtbxmname.Text +"',Address_brgy ='" + addressbrg.Text + "',Address_Muni ='" +addressmun.Text + "',Address_Prov ='" +addresspro.Text +"',Farm_brgy = '" + farmbr.Text + "',Farm_Muni = '" +farmmuni.Text + "',Farm_Prov = '" +farmprp.Text + "',Land_acers = '" + guna2TextBox1.Text+"'  WHERE ID = " + Convert.ToInt32(memberform.PrimaryId);
       
                executeQuery(adduser, "Edit successful", "Edit Message");
                loadrecord();
    
                this.Close();
            }
        }
    }
}
