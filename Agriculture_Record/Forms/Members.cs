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
    public partial class Members : Form
    {
        MySqlCommand cm;
        MySqlCommand cm2;
        MySqlDataReader dr;
        private string primaryid;
        public Members()
        {
            InitializeComponent();
            loadrecord();
        }

        public void SetPrimaryId(string value)
        {
            primaryid = value;
        }
 
        public string PrimaryId
        {
            get { return primaryid; }
        }


    
        


            public void loadrecord()
             {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);

            try
            {
                dataGridView1.Rows.Clear();
                dbconnect.Open();

                // Fetch data
                using (MySqlCommand cm = new MySqlCommand("SELECT * FROM members", dbconnect))
                using (MySqlDataReader dr = cm.ExecuteReader())
                {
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

                        string fullname = lname + ", " + fname + ", " + mname + ".";
                        string fulladdress = address1 + ", " + address2 + ", " + address3;
                        string fullfarm = farm_loc1 + ", " + farm_loc2 + ", " + farm_loc3;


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


                        dataGridView1.Rows.Add(row);
                    }
                }
                using (MySqlCommand cm2 = new MySqlCommand("SELECT COUNT(*) FROM members", dbconnect))
                {
                    int userCount = Convert.ToInt32(cm2.ExecuteScalar());
                    lblcount.Text = Convert.ToString(userCount);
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
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string colname = dataGridView1.Columns[e.ColumnIndex].Name;

                if (colname == "btnuseredit")
                {
                    //edit 

                    int selectedID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    Add_Forms.Add_Members editmember = new Add_Forms.Add_Members(this);

                    //MessageBox.Show(this.dataGridView1.CurrentRow.Cells[0].Value.ToString());
                    MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);

                    try
                    {
                        dbconnect.Open();

                        // Fetch data
                        using (MySqlCommand cm = new MySqlCommand("SELECT * FROM members WHERE ID = " + selectedID, dbconnect))
                        using (MySqlDataReader dr = cm.ExecuteReader())
                        {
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

                                DateTime dateRegistered = Convert.ToDateTime(dr["Date_Registered"]);
                                string land = dr["Land_acers"].ToString();


                                int seed1Value = Convert.ToInt32(dr["Seed_1"]);
                                int seed2Value = Convert.ToInt32(dr["Seed_2"]);


                                int fert1Value = Convert.ToInt32(dr["Fertilizer_1"]);
                                int fert2Value = Convert.ToInt32(dr["Fertilizer_2"]);


                                editmember.txtbxlname.Text = lname;
                                editmember.txtbxfname.Text = fname;
                                editmember.txtbxmname.Text = mname;

                                editmember.addressbrg.Text = address1;
                                editmember.addressmun.Text = address2;
                                editmember.addresspro.Text = address3;

                                editmember.farmbr.Text = farm_loc1;
                                editmember.farmmuni.Text = farm_loc2;
                                editmember.farmprp.Text = farm_loc3;

                                editmember.guna2DateTimePicker1.Value = dateRegistered;
                                editmember.guna2DateTimePicker1.Enabled = false;
                                editmember.guna2TextBox1.Text = land;

                                SetPrimaryId(selectedID.ToString());

                                editmember.guna2Button2.Visible = false;
                                editmember.guna2Button1.Visible = true;
                                editmember.lbltitle.Text = "Edit Members";
                                editmember.ShowDialog();


                            }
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
                if (colname == "btndel")
                {
                    //delete

                    if (MessageBox.Show("Are you sure You want to Delete this Member?", "Delete Member", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                        try
                        {
                            dbconnect.Open();
                            string deletecmd = "DELETE FROM members WHERE ID = " + this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            cm = new MySqlCommand(deletecmd, dbconnect);
                            dr = cm.ExecuteReader();
                            loadrecord();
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                {
                    connection.Open();

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        bool isCheckedSeed1 = row.Cells["checkbx1"].Value != null && (bool)row.Cells["checkbx1"].Value;
                        bool isCheckedSeed2 = row.Cells["checkbx2"].Value != null && (bool)row.Cells["checkbx2"].Value;

                        bool isCheckedfert1 = row.Cells["checkbx3"].Value != null && (bool)row.Cells["checkbx3"].Value;
                        bool isCheckedfert2 = row.Cells["checkbx4"].Value != null && (bool)row.Cells["checkbx4"].Value;

                        int memberId = Convert.ToInt32(row.Cells["ID"].Value);

                        string updateQuerySeed1 = "UPDATE members SET Seed_1 = @IsBenefitReceived WHERE ID = @MemberID";
                       
                        using (MySqlCommand updateCommandSeed1 = new MySqlCommand(updateQuerySeed1, connection))
                        {
                            updateCommandSeed1.Parameters.AddWithValue("@MemberID", memberId);
                            updateCommandSeed1.Parameters.AddWithValue("@IsBenefitReceived", isCheckedSeed1 ? 1 : 0);
                            updateCommandSeed1.ExecuteNonQuery();
                        }

                        string updateQuerySeed2 = "UPDATE members SET Seed_2 = @IsBenefitReceived WHERE ID = @MemberID";
                        using (MySqlCommand updateCommandSeed2 = new MySqlCommand(updateQuerySeed2, connection))
                        {
                            updateCommandSeed2.Parameters.AddWithValue("@MemberID", memberId);
                            updateCommandSeed2.Parameters.AddWithValue("@IsBenefitReceived", isCheckedSeed2 ? 1 : 0);
                            updateCommandSeed2.ExecuteNonQuery();
                        }

                        string updateQueryfert1 = "UPDATE members SET Fertilizer_1 = @IsBenefitReceived WHERE ID = @MemberID";
                        using (MySqlCommand updateCommandSeed2 = new MySqlCommand(updateQueryfert1, connection))
                        {
                            updateCommandSeed2.Parameters.AddWithValue("@MemberID", memberId);
                            updateCommandSeed2.Parameters.AddWithValue("@IsBenefitReceived", isCheckedfert1 ? 1 : 0);
                            updateCommandSeed2.ExecuteNonQuery();
                        }

                        string updateQueryfert2 = "UPDATE members SET Fertilizer_2 = @IsBenefitReceived WHERE ID = @MemberID";
                        using (MySqlCommand updateCommandSeed2 = new MySqlCommand(updateQueryfert2, connection))
                        {
                            updateCommandSeed2.Parameters.AddWithValue("@MemberID", memberId);
                            updateCommandSeed2.Parameters.AddWithValue("@IsBenefitReceived", isCheckedfert2 ? 1 : 0);
                            updateCommandSeed2.ExecuteNonQuery();
                        }


                    }

                    MessageBox.Show("Data saved successfully.", "Status Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Add_Forms.Add_Members f = new Add_Forms.Add_Members(this);
            f.ShowDialog();
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isVisible = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchQuery))
                    {
                        isVisible = true;
                        break;
                    }
                }
                row.Visible = isVisible;
            }
        }
    }
}
