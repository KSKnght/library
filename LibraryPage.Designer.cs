namespace library
{
    partial class LibraryPage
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
            this.pnlTable = new System.Windows.Forms.Panel();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.flpAddButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.flpTableSeach = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.tbTableSearch = new System.Windows.Forms.TextBox();
            this.lblTableSearch = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTable.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.flpAddButtons.SuspendLayout();
            this.flpTableSeach.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTable
            // 
            this.pnlTable.Controls.Add(this.flowLayoutPanel1);
            this.pnlTable.Controls.Add(this.pnlSearch);
            this.pnlTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTable.Location = new System.Drawing.Point(0, 0);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(800, 450);
            this.pnlTable.TabIndex = 0;
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.flpTableSeach);
            this.pnlSearch.Controls.Add(this.flpAddButtons);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(0, 0);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(800, 51);
            this.pnlSearch.TabIndex = 0;
            // 
            // flpAddButtons
            // 
            this.flpAddButtons.Controls.Add(this.btnAddBook);
            this.flpAddButtons.Controls.Add(this.btnAddStudent);
            this.flpAddButtons.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpAddButtons.Location = new System.Drawing.Point(0, 0);
            this.flpAddButtons.Name = "flpAddButtons";
            this.flpAddButtons.Padding = new System.Windows.Forms.Padding(10);
            this.flpAddButtons.Size = new System.Drawing.Size(443, 51);
            this.flpAddButtons.TabIndex = 2;
            // 
            // flpTableSeach
            // 
            this.flpTableSeach.Controls.Add(this.tbTableSearch);
            this.flpTableSeach.Controls.Add(this.lblTableSearch);
            this.flpTableSeach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTableSeach.Location = new System.Drawing.Point(443, 0);
            this.flpTableSeach.Name = "flpTableSeach";
            this.flpTableSeach.Padding = new System.Windows.Forms.Padding(9);
            this.flpTableSeach.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.flpTableSeach.Size = new System.Drawing.Size(357, 51);
            this.flpTableSeach.TabIndex = 3;
            // 
            // btnAddBook
            // 
            this.btnAddBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(46)))), ((int)(((byte)(51)))));
            this.btnAddBook.FlatAppearance.BorderSize = 0;
            this.btnAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook.Font = new System.Drawing.Font("JetBrainsMono NF Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.btnAddBook.Location = new System.Drawing.Point(13, 13);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(122, 30);
            this.btnAddBook.TabIndex = 4;
            this.btnAddBook.Text = "Add Book";
            this.btnAddBook.UseVisualStyleBackColor = false;
            // 
            // btnAddStudent
            // 
            this.btnAddStudent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(46)))), ((int)(((byte)(51)))));
            this.btnAddStudent.FlatAppearance.BorderSize = 0;
            this.btnAddStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddStudent.Font = new System.Drawing.Font("JetBrainsMono NF Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.btnAddStudent.Location = new System.Drawing.Point(141, 13);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(151, 30);
            this.btnAddStudent.TabIndex = 5;
            this.btnAddStudent.Text = "Add Student";
            this.btnAddStudent.UseVisualStyleBackColor = false;
            // 
            // tbTableSearch
            // 
            this.tbTableSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.tbTableSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbTableSearch.Font = new System.Drawing.Font("JetBrainsMonoNL NFP", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTableSearch.Location = new System.Drawing.Point(158, 12);
            this.tbTableSearch.Name = "tbTableSearch";
            this.tbTableSearch.Size = new System.Drawing.Size(178, 22);
            this.tbTableSearch.TabIndex = 0;
            // 
            // lblTableSearch
            // 
            this.lblTableSearch.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTableSearch.Font = new System.Drawing.Font("JetBrainsMonoNL NF SemiBold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.lblTableSearch.Location = new System.Drawing.Point(6, 9);
            this.lblTableSearch.Name = "lblTableSearch";
            this.lblTableSearch.Size = new System.Drawing.Size(146, 28);
            this.lblTableSearch.TabIndex = 2;
            this.lblTableSearch.Text = "Search";
            this.lblTableSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 51);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(8);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(800, 399);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // LibraryPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlTable);
            this.Name = "LibraryPage";
            this.Text = "LibraryPage";
            this.pnlTable.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.flpAddButtons.ResumeLayout(false);
            this.flpTableSeach.ResumeLayout(false);
            this.flpTableSeach.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTable;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.FlowLayoutPanel flpTableSeach;
        private System.Windows.Forms.FlowLayoutPanel flpAddButtons;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.TextBox tbTableSearch;
        private System.Windows.Forms.Label lblTableSearch;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}