
namespace Agriculture_Record.Add_Forms
{
    partial class Add_File
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Add_File));
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.lbltitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbxfilename = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtbxdes = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnbrowse = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnedit = new Guna.UI2.WinForms.Guna2Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 22;
            this.guna2Elipse1.TargetControl = this;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.lbltitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(408, 54);
            this.panel1.TabIndex = 33;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(357, 9);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(34, 31);
            this.button1.TabIndex = 28;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.Font = new System.Drawing.Font("Franklin Gothic Book", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.Color.White;
            this.lbltitle.Location = new System.Drawing.Point(111, 9);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(210, 34);
            this.lbltitle.TabIndex = 3;
            this.lbltitle.Text = "Add Documents";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(76, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 35;
            this.label1.Text = "Select File:";
            // 
            // txtbxfilename
            // 
            this.txtbxfilename.BorderColor = System.Drawing.Color.Black;
            this.txtbxfilename.BorderRadius = 15;
            this.txtbxfilename.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbxfilename.DefaultText = "";
            this.txtbxfilename.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbxfilename.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbxfilename.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbxfilename.DisabledState.Parent = this.txtbxfilename;
            this.txtbxfilename.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbxfilename.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.txtbxfilename.FocusedState.Parent = this.txtbxfilename;
            this.txtbxfilename.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbxfilename.ForeColor = System.Drawing.Color.Black;
            this.txtbxfilename.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.txtbxfilename.HoverState.Parent = this.txtbxfilename;
            this.txtbxfilename.Location = new System.Drawing.Point(80, 120);
            this.txtbxfilename.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtbxfilename.Name = "txtbxfilename";
            this.txtbxfilename.PasswordChar = '\0';
            this.txtbxfilename.PlaceholderForeColor = System.Drawing.Color.Silver;
            this.txtbxfilename.PlaceholderText = "Select File";
            this.txtbxfilename.SelectedText = "";
            this.txtbxfilename.ShadowDecoration.Parent = this.txtbxfilename;
            this.txtbxfilename.Size = new System.Drawing.Size(217, 46);
            this.txtbxfilename.TabIndex = 34;
            this.txtbxfilename.TextOffset = new System.Drawing.Point(8, 0);
            // 
            // txtbxdes
            // 
            this.txtbxdes.BorderColor = System.Drawing.Color.Black;
            this.txtbxdes.BorderRadius = 15;
            this.txtbxdes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtbxdes.DefaultText = "";
            this.txtbxdes.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtbxdes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtbxdes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbxdes.DisabledState.Parent = this.txtbxdes;
            this.txtbxdes.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtbxdes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.txtbxdes.FocusedState.Parent = this.txtbxdes;
            this.txtbxdes.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbxdes.ForeColor = System.Drawing.Color.Black;
            this.txtbxdes.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.txtbxdes.HoverState.Parent = this.txtbxdes;
            this.txtbxdes.Location = new System.Drawing.Point(80, 214);
            this.txtbxdes.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtbxdes.Name = "txtbxdes";
            this.txtbxdes.PasswordChar = '\0';
            this.txtbxdes.PlaceholderForeColor = System.Drawing.Color.Silver;
            this.txtbxdes.PlaceholderText = "Insert Descrip";
            this.txtbxdes.SelectedText = "";
            this.txtbxdes.ShadowDecoration.Parent = this.txtbxdes;
            this.txtbxdes.Size = new System.Drawing.Size(217, 46);
            this.txtbxdes.TabIndex = 36;
            this.txtbxdes.TextOffset = new System.Drawing.Point(8, 0);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(76, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 20);
            this.label2.TabIndex = 37;
            this.label2.Text = "File Description";
            // 
            // btnbrowse
            // 
            this.btnbrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnbrowse.BorderRadius = 12;
            this.btnbrowse.CheckedState.Parent = this.btnbrowse;
            this.btnbrowse.CustomImages.Parent = this.btnbrowse;
            this.btnbrowse.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(164)))), ((int)(((byte)(100)))));
            this.btnbrowse.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbrowse.ForeColor = System.Drawing.Color.White;
            this.btnbrowse.HoverState.Parent = this.btnbrowse;
            this.btnbrowse.Image = ((System.Drawing.Image)(resources.GetObject("btnbrowse.Image")));
            this.btnbrowse.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnbrowse.Location = new System.Drawing.Point(165, 77);
            this.btnbrowse.Name = "btnbrowse";
            this.btnbrowse.ShadowDecoration.Parent = this.btnbrowse;
            this.btnbrowse.Size = new System.Drawing.Size(93, 38);
            this.btnbrowse.TabIndex = 38;
            this.btnbrowse.Text = "Browse";
            this.btnbrowse.TextOffset = new System.Drawing.Point(8, 0);
            this.btnbrowse.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.BorderRadius = 22;
            this.guna2Button2.CheckedState.Parent = this.guna2Button2;
            this.guna2Button2.CustomImages.Parent = this.guna2Button2;
            this.guna2Button2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.guna2Button2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.HoverState.Parent = this.guna2Button2;
            this.guna2Button2.Image = ((System.Drawing.Image)(resources.GetObject("guna2Button2.Image")));
            this.guna2Button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.guna2Button2.Location = new System.Drawing.Point(237, 305);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.ShadowDecoration.Parent = this.guna2Button2;
            this.guna2Button2.Size = new System.Drawing.Size(154, 45);
            this.guna2Button2.TabIndex = 39;
            this.guna2Button2.Text = "Add Document";
            this.guna2Button2.TextOffset = new System.Drawing.Point(4, 0);
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnedit
            // 
            this.btnedit.BorderRadius = 22;
            this.btnedit.CheckedState.Parent = this.btnedit;
            this.btnedit.CustomImages.Parent = this.btnedit;
            this.btnedit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(147)))), ((int)(((byte)(114)))));
            this.btnedit.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnedit.ForeColor = System.Drawing.Color.White;
            this.btnedit.HoverState.Parent = this.btnedit;
            this.btnedit.Image = ((System.Drawing.Image)(resources.GetObject("btnedit.Image")));
            this.btnedit.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnedit.Location = new System.Drawing.Point(237, 254);
            this.btnedit.Name = "btnedit";
            this.btnedit.ShadowDecoration.Parent = this.btnedit;
            this.btnedit.Size = new System.Drawing.Size(154, 45);
            this.btnedit.TabIndex = 40;
            this.btnedit.Text = "Edit Members";
            this.btnedit.TextOffset = new System.Drawing.Point(4, 0);
            this.btnedit.Visible = false;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click);
            // 
            // Add_File
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 362);
            this.ControlBox = false;
            this.Controls.Add(this.btnedit);
            this.Controls.Add(this.guna2Button2);
            this.Controls.Add(this.btnbrowse);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtbxdes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtbxfilename);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Add_File";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add_File";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        public System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Label label2;
        public Guna.UI2.WinForms.Guna2TextBox txtbxdes;
        private System.Windows.Forms.Label label1;
        public Guna.UI2.WinForms.Guna2TextBox txtbxfilename;
        public Guna.UI2.WinForms.Guna2Button guna2Button2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        public Guna.UI2.WinForms.Guna2Button btnedit;
        public Guna.UI2.WinForms.Guna2Button btnbrowse;
    }
}