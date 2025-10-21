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
    public partial class archieve : Form
    {
        MySqlCommand cm;
        MySqlDataReader dr;
        public archieve()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                string colname = dataGridView1.Columns[e.ColumnIndex].Name;

                if (colname == "btnreturn")
                {

                    if (MessageBox.Show("Return this File?", "Return Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        archivefile(Convert.ToInt32(this.dataGridView1.CurrentRow.Cells[0].Value.ToString()));
                        MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                        try
                        {
                            dbconnect.Open();


                            string deletecmd = "DELETE FROM archieve WHERE ID = " + this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            cm = new MySqlCommand(deletecmd, dbconnect);

                            dr = cm.ExecuteReader();
                            MessageBox.Show("File Returned", "Archieve Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);


                            userload();


                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        finally
                        {
                            dbconnect.Close();
                        }

                        userload();

                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

            }
        }



        public void archivefile(int fileId)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                {
                    connection.Open();

                    //QUERY PARE MA SELECT UNG IBABANLIK
                    string selectQuery = "SELECT filename, data, dateadded, filetype, filedescription FROM archieve WHERE ID = @FileID";
                    using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@FileID", fileId);

                        using (MySqlDataReader reader = selectCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string filename = reader.GetString("filename");
                                byte[] data = (byte[])reader["data"];
                                DateTime dateadded = reader.GetDateTime("dateadded");

                                string filetype = reader.GetString("filetype");


                                string filedescription = reader.GetString("filedescription");

                                reader.Close();



                                // QUERY PARA BUMALIK DUN SA FILE FUNCTION
                                string insertQuery = "INSERT INTO file (filename, data, dateadded,filetype, filedescription) VALUES (@FileName, @Data, @DateAdded,@FileType, @FileDescription)";
                                using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection))
                                {
                                    insertCommand.Parameters.AddWithValue("@FileName", filename);
                                    insertCommand.Parameters.AddWithValue("@Data", data);
                                    insertCommand.Parameters.AddWithValue("@FileType", filetype);
                                    insertCommand.Parameters.AddWithValue("@FileDescription", filedescription);
                                    insertCommand.Parameters.AddWithValue("@DateAdded", dateadded);

                                    insertCommand.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Returning File Failed!");
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //METHOD PARA MAG LOAD,PER CHANGE
        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {

                dataGridView1.Rows.Clear();
                dbconnect.Open();
                cm = new MySqlCommand("SELECT * FROM archieve", dbconnect);
                dr = cm.ExecuteReader();
                int recordcount = 0;
                while (dr.Read())
                {
                    dataGridView1.Rows.Add(dr["ID"].ToString(), dr["filename"].ToString(), dr["filetype"].ToString(), DateTime.Parse(dr["dateadded"].ToString()).ToShortDateString(), dr["filedescription"].ToString());
                    recordcount++;
                }

                lblcount.Text = recordcount.ToString();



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

        private void archieve_Load(object sender, EventArgs e)
        {
            userload();
        }

        //SEARCH BAR
        private void txtSearch_TextChanged(object sender, EventArgs e)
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

        //COMBOBOX TO FILTER
        private void guna2ComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            string selectedFileType = guna2ComboBox1.SelectedItem.ToString().ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isVisible = false;

                string fileType = row.Cells[2].Value?.ToString().ToLower();

                if (selectedFileType == "all")
                {
                    isVisible = true;
                }
                else if (selectedFileType == "excel" && (fileType == "xlsx" || fileType == "xls"))
                {
                    isVisible = true;
                }
                else if (selectedFileType == "doc" && (fileType == "doc" || fileType == "docx"))
                {
                    isVisible = true;
                }
                else if (fileType != null && fileType.Equals(selectedFileType, StringComparison.OrdinalIgnoreCase))
                {
                    isVisible = true;
                }

                row.Visible = isVisible;
            }
        }
    }
}
