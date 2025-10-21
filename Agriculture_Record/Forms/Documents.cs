using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Agriculture_Record.Forms
{
    public partial class Documents : Form
    {
        MySqlCommand cm;
        MySqlDataReader dr;
        public Documents()
        {
            InitializeComponent();
        }
        private string primaryid;


        public string PrimaryId
        {
            get { return primaryid; }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string colname = dataGridView1.Columns[e.ColumnIndex].Name;

                if (colname == "btndl")
                {

                    if (MessageBox.Show("Download this File?", "Download Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        string fileName = dataGridView1.Rows[e.RowIndex].Cells["Column2"].Value.ToString();
                        MySqlConnection connection = new MySqlConnection(Form1.connectstring);
                        try
                        {

                            connection.Open();
                            string sql = "select * from file where filename=@FileName";
                            MySqlCommand cmd = new MySqlCommand(sql, connection);
                            cmd.Parameters.AddWithValue("@FileName", fileName);
                            MySqlDataReader dr = cmd.ExecuteReader();
                            byte[] data = null;
                            while (dr.Read())
                            {
                                data = (byte[])dr["data"];
                            }
                            dr.Close();
                            connection.Close();

                            if (data != null)
                            {
                                //change ung file path nung pc base sa download folder ng user
                                using (var fs = new FileStream(Path.Combine("C:\\Users\\pc-3\\Downloads", fileName), FileMode.Create, FileAccess.Write))
                                {
                                    fs.Write(data, 0, data.Length);
                                }

                                MessageBox.Show("File downloaded successfully.");
                            }
                            else
                            {
                                MessageBox.Show("File not found.");
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        finally
                        {
                            connection.Close();
                        }
                    }


                }
                else if (colname == "btnuseredit")
                {


                    int selectedID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    Add_Forms.Add_File editfile = new Add_Forms.Add_File(this);

                    editfile.txtbxfilename.Text = this.dataGridView1.CurrentRow.Cells[1].Value.ToString();
                    editfile.txtbxdes.Text = this.dataGridView1.CurrentRow.Cells[4].Value.ToString();
                    editfile.guna2Button2.Visible = false;
                    editfile.btnbrowse.Enabled = false;
                    //editfile.btnbrowse.ForeColor = System.Drawing.Color.Red;
                    primaryid = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();

                    editfile.lbltitle.Text = "Edit Documents";
                    editfile.btnedit.Visible = true;
                    editfile.ShowDialog();

                }
                else if (colname == "btndel")
                {
                    if (MessageBox.Show("Are you sure You want to Delete this File?", "Delete File", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                   
                        archivefile(Convert.ToInt32(this.dataGridView1.CurrentRow.Cells[0].Value.ToString()));
                        MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                        try
                        {
                            dbconnect.Open();


                            string deletecmd = "DELETE FROM file WHERE ID = " + this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            cm = new MySqlCommand(deletecmd, dbconnect);

                            dr = cm.ExecuteReader();
                            MessageBox.Show("File Archieve", "File Manager", MessageBoxButtons.OK, MessageBoxIcon.Information);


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

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Add_Forms.Add_File f = new Add_Forms.Add_File(this);
            f.ShowDialog();
        }
        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {

                dataGridView1.Rows.Clear();
                dbconnect.Open();
                cm = new MySqlCommand("SELECT * FROM file", dbconnect);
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

        private void Documents_Load(object sender, EventArgs e)
        {
            userload();
        }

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
                }else if (selectedFileType == "doc" && (fileType == "doc" || fileType == "docx"))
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

        public void archivefile(int fileId)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                {
                    connection.Open();

                    string selectQuery = "SELECT filename, data, dateadded, filetype, filedescription FROM file WHERE ID = @FileID";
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



                                string insertQuery = "INSERT INTO archieve (filename, data, dateadded,filetype, filedescription) VALUES (@FileName, @Data, @DateAdded,@FileType, @FileDescription)";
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
                                MessageBox.Show("File not archived.");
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

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
