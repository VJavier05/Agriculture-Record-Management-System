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

namespace Agriculture_Record.Add_Forms
{
    public partial class Add_File : Form
    {
        private Forms.Documents fileform;
        MySqlCommand cm;
        MySqlDataReader dr;
        public Add_File(Forms.Documents form1)
        {
            InitializeComponent();
            this.fileform = form1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string filePath, selectedFilter, selectedFileType;


        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {

                fileform.dataGridView1.Rows.Clear();
                    dbconnect.Open();
                    cm = new MySqlCommand("SELECT * FROM file", dbconnect);
                    dr = cm.ExecuteReader();
                    int counter = 0;
                    while (dr.Read())
                    {
                    fileform.dataGridView1.Rows.Add(dr["ID"].ToString(), dr["filename"].ToString(), dr["filetype"].ToString(), DateTime.Parse(dr["dateadded"].ToString()).ToShortDateString(), dr["filedescription"].ToString());
                    counter++;
                    }

                fileform.lblcount.Text = counter.ToString();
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

        private void btnedit_Click(object sender, EventArgs e)
        {
            string textvalue = txtbxfilename.Text;

            if (textvalue.EndsWith("doc") || textvalue.EndsWith("docx") || textvalue.EndsWith("png") || textvalue.EndsWith("jpeg") || textvalue.EndsWith("jpg") || textvalue.EndsWith("xls") || textvalue.EndsWith("xlsx") || textvalue.EndsWith("pdf"))
            {


                try
                {
                    using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                    {
                        connection.Open();
                        //string adduser = "UPDATE sk_member SET fname ='" + txtbxFname.Text + "',mname ='" + txtbxmname.Text + "',lname = '" + txtbxlname.Text + "',age = '" + age + "',birthdays = '" + formattedBirthday + "',contactnumber = '" + txtbxcontact.Text + "',gender = '" + gender + "',address = '" + txtbxaddress.Text + "', status = 'Inactive' WHERE ID = " + Convert.ToInt32(skform.primaryid);

                        string insertSql = "UPDATE file SET filename = @FileName ,filedescription = @Filedescription WHERE ID = @id";
                        MySqlCommand insertCommand = new MySqlCommand(insertSql, connection);
                        insertCommand.Parameters.AddWithValue("@FileName", txtbxfilename.Text);

                        insertCommand.Parameters.AddWithValue("@Filedescription", txtbxdes.Text);
                        insertCommand.Parameters.AddWithValue("@id", Convert.ToInt32(fileform.PrimaryId));
                        insertCommand.ExecuteNonQuery();
                    }

                    MessageBox.Show("File edited and saved successfully.");
                    userload();
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please file type at the end of file name");

            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string textvalue = txtbxfilename.Text;

            if (textvalue.EndsWith("doc") || textvalue.EndsWith("docx") || textvalue.EndsWith("png") || textvalue.EndsWith("jpeg") || textvalue.EndsWith("jpg") || textvalue.EndsWith("xls") || textvalue.EndsWith("xlsx") || textvalue.EndsWith("pdf"))
            {
                //date here

                try
                {
                    using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                    {
                        connection.Open();
                        DateTime currentDate = DateTime.Now;

                        string formattedDate = currentDate.ToString("yyyy-MM-dd");
                        string insertSql = "INSERT INTO file (filename, data, filetype,dateadded,filedescription) VALUES (@FileName, @Data, @FileType, @Dateadded, @Filedescription)";
                        MySqlCommand insertCommand = new MySqlCommand(insertSql, connection);
                        insertCommand.Parameters.AddWithValue("@FileName", txtbxfilename.Text);
                        insertCommand.Parameters.AddWithValue("@Data", File.ReadAllBytes(filePath));
                        insertCommand.Parameters.AddWithValue("@FileType", selectedFileType);
                        insertCommand.Parameters.AddWithValue("@Dateadded", formattedDate);
                        insertCommand.Parameters.AddWithValue("@Filedescription", txtbxdes.Text);
              
                        insertCommand.ExecuteNonQuery();
                        connection.Close();
                    }

                    MessageBox.Show("File uploaded and saved successfully.","File Function" ,MessageBoxButtons.OK,MessageBoxIcon.Information);
                    fileform.guna2ComboBox1.SelectedIndex = 0;
                    userload();
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
             
            }
            else
            {
                MessageBox.Show("Please add a file and file type!");
            }

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {

                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "PDF Files (*.pdf)|*.pdf|Word Files (*.doc; *.docx)|*.doc;*.docx|Excel Files (*.xls; *.xlsx)|*.xls;*.xlsx|JPEG Files (*.jpg; *.jpeg)|*.jpg;*.jpeg|PNG Files (*.png)|*.png";
                    openFileDialog.FilterIndex = 1;  // Set the default filter index

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        filePath = openFileDialog.FileName;
                        selectedFilter = openFileDialog.Filter;
                        selectedFileType = openFileDialog.SafeFileName.Substring(openFileDialog.SafeFileName.LastIndexOf('.') + 1);



                        txtbxfilename.Text = Path.GetFileName(filePath);
 


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                MySqlConnection connection = new MySqlConnection(Form1.connectstring);
                connection.Close();
            }
        }
    }
}
