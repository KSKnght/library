namespace library
{
    partial class Form1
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.flpFormContent = new System.Windows.Forms.FlowLayoutPanel();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.userTextField1 = new library.user_controls.UserTextField();
            this.userTextField2 = new library.user_controls.UserTextField();
            this.userTextField3 = new library.user_controls.UserTextField();
            this.userTextField4 = new library.user_controls.UserTextField();
            this.userTextField5 = new library.user_controls.UserTextField();
            this.userTextField6 = new library.user_controls.UserTextField();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.flpGenreList = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.AuthorLabel = new System.Windows.Forms.Label();
            this.flpAuthorList = new System.Windows.Forms.FlowLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader.SuspendLayout();
            this.flpFormContent.SuspendLayout();
            this.flpButtons.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblName);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(5);
            this.pnlHeader.Size = new System.Drawing.Size(569, 46);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName.Font = new System.Drawing.Font("JetBrainsMonoNL NF Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.lblName.Location = new System.Drawing.Point(5, 5);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(559, 36);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "Add/Edit";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpFormContent
            // 
            this.flpFormContent.Controls.Add(this.userTextField1);
            this.flpFormContent.Controls.Add(this.userTextField2);
            this.flpFormContent.Controls.Add(this.userTextField3);
            this.flpFormContent.Controls.Add(this.userTextField4);
            this.flpFormContent.Controls.Add(this.userTextField5);
            this.flpFormContent.Controls.Add(this.userTextField6);
            this.flpFormContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpFormContent.Location = new System.Drawing.Point(0, 46);
            this.flpFormContent.Name = "flpFormContent";
            this.flpFormContent.Padding = new System.Windows.Forms.Padding(20);
            this.flpFormContent.Size = new System.Drawing.Size(569, 208);
            this.flpFormContent.TabIndex = 1;
            // 
            // flpButtons
            // 
            this.flpButtons.Controls.Add(this.btnCancel);
            this.flpButtons.Controls.Add(this.btnSubmit);
            this.flpButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpButtons.Location = new System.Drawing.Point(0, 491);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Padding = new System.Windows.Forms.Padding(5);
            this.flpButtons.Size = new System.Drawing.Size(569, 76);
            this.flpButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(128)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("JetBrainsMono NF Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.btnCancel.Location = new System.Drawing.Point(434, 8);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(122, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("JetBrainsMono NF Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.btnSubmit.Location = new System.Drawing.Point(306, 8);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(122, 30);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            // 
            // userTextField1
            // 
            this.userTextField1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.userTextField1.Location = new System.Drawing.Point(23, 23);
            this.userTextField1.Name = "userTextField1";
            this.userTextField1.Size = new System.Drawing.Size(239, 52);
            this.userTextField1.TabIndex = 0;
            this.userTextField1.Title = "Name";
            this.userTextField1.Value = "";
            // 
            // userTextField2
            // 
            this.userTextField2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.userTextField2.Location = new System.Drawing.Point(268, 23);
            this.userTextField2.Name = "userTextField2";
            this.userTextField2.Size = new System.Drawing.Size(239, 52);
            this.userTextField2.TabIndex = 1;
            this.userTextField2.Title = "Email";
            this.userTextField2.Value = "";
            // 
            // userTextField3
            // 
            this.userTextField3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.userTextField3.Location = new System.Drawing.Point(23, 81);
            this.userTextField3.Name = "userTextField3";
            this.userTextField3.Size = new System.Drawing.Size(239, 52);
            this.userTextField3.TabIndex = 2;
            this.userTextField3.Title = "Phone";
            this.userTextField3.Value = "";
            // 
            // userTextField4
            // 
            this.userTextField4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.userTextField4.Location = new System.Drawing.Point(268, 81);
            this.userTextField4.Name = "userTextField4";
            this.userTextField4.Size = new System.Drawing.Size(239, 52);
            this.userTextField4.TabIndex = 3;
            this.userTextField4.Title = "Title";
            this.userTextField4.Value = "";
            // 
            // userTextField5
            // 
            this.userTextField5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.userTextField5.Location = new System.Drawing.Point(23, 139);
            this.userTextField5.Name = "userTextField5";
            this.userTextField5.Size = new System.Drawing.Size(239, 52);
            this.userTextField5.TabIndex = 4;
            this.userTextField5.Title = "Author";
            this.userTextField5.Value = "";
            // 
            // userTextField6
            // 
            this.userTextField6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.userTextField6.Location = new System.Drawing.Point(268, 139);
            this.userTextField6.Name = "userTextField6";
            this.userTextField6.Size = new System.Drawing.Size(239, 52);
            this.userTextField6.TabIndex = 5;
            this.userTextField6.Title = "Genre";
            this.userTextField6.Value = "";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.flpGenreList);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(287, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(279, 231);
            this.panel2.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label1);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(279, 39);
            this.panel4.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("JetBrainsMonoNL NFM ExtraLight", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(279, 39);
            this.label1.TabIndex = 9;
            this.label1.Text = "Genres";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpGenreList
            // 
            this.flpGenreList.AutoScroll = true;
            this.flpGenreList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpGenreList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpGenreList.Location = new System.Drawing.Point(0, 39);
            this.flpGenreList.Name = "flpGenreList";
            this.flpGenreList.Size = new System.Drawing.Size(279, 192);
            this.flpGenreList.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flpAuthorList);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(278, 231);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.AuthorLabel);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(278, 39);
            this.panel3.TabIndex = 0;
            // 
            // AuthorLabel
            // 
            this.AuthorLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AuthorLabel.Font = new System.Drawing.Font("JetBrainsMonoNL NFM ExtraLight", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AuthorLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.AuthorLabel.Location = new System.Drawing.Point(0, 0);
            this.AuthorLabel.Name = "AuthorLabel";
            this.AuthorLabel.Size = new System.Drawing.Size(278, 39);
            this.AuthorLabel.TabIndex = 8;
            this.AuthorLabel.Text = "Authors";
            this.AuthorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpAuthorList
            // 
            this.flpAuthorList.AutoScroll = true;
            this.flpAuthorList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAuthorList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpAuthorList.Location = new System.Drawing.Point(0, 39);
            this.flpAuthorList.Name = "flpAuthorList";
            this.flpAuthorList.Size = new System.Drawing.Size(278, 192);
            this.flpAuthorList.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 254);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(569, 237);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(569, 567);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.flpFormContent);
            this.Controls.Add(this.flpButtons);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlHeader.ResumeLayout(false);
            this.flpFormContent.ResumeLayout(false);
            this.flpButtons.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.FlowLayoutPanel flpFormContent;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblName;
        private user_controls.UserTextField userTextField1;
        private user_controls.UserTextField userTextField2;
        private user_controls.UserTextField userTextField3;
        private user_controls.UserTextField userTextField4;
        private user_controls.UserTextField userTextField5;
        private user_controls.UserTextField userTextField6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.FlowLayoutPanel flpGenreList;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flpAuthorList;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label AuthorLabel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}