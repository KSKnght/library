namespace library.user_controls
{
    partial class UserTextField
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.FieldTextBox = new System.Windows.Forms.TextBox();
            this.FieldLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.FieldTextBox);
            this.panel1.Controls.Add(this.FieldLabel);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(336, 46);
            this.panel1.TabIndex = 1;
            // 
            // FieldTextBox
            // 
            this.FieldTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.FieldTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FieldTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FieldTextBox.Font = new System.Drawing.Font("JetBrainsMonoNL NFM", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FieldTextBox.Location = new System.Drawing.Point(0, 27);
            this.FieldTextBox.Name = "FieldTextBox";
            this.FieldTextBox.Size = new System.Drawing.Size(336, 20);
            this.FieldTextBox.TabIndex = 9;
            // 
            // FieldLabel
            // 
            this.FieldLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.FieldLabel.Font = new System.Drawing.Font("JetBrainsMonoNL NFM ExtraLight", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FieldLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.FieldLabel.Location = new System.Drawing.Point(0, 0);
            this.FieldLabel.Name = "FieldLabel";
            this.FieldLabel.Size = new System.Drawing.Size(336, 27);
            this.FieldLabel.TabIndex = 8;
            this.FieldLabel.Text = "Add/Edit";
            this.FieldLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UserTextField
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.Controls.Add(this.panel1);
            this.Name = "UserTextField";
            this.Size = new System.Drawing.Size(342, 52);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox FieldTextBox;
        private System.Windows.Forms.Label FieldLabel;
    }
}
