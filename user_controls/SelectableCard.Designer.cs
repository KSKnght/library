namespace library.user_controls
{
    partial class SelectableCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblItemName;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblItemName = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblItemName
            this.lblItemName.AutoSize = true;
            this.lblItemName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemName.Font = new System.Drawing.Font("JetBrainsMonoNL NF", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(198)))), ((int)(((byte)(170)))));
            this.lblItemName.Location = new System.Drawing.Point(0, 0);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(35, 15);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "Item";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // SelectableCard
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(75)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.lblItemName);
            this.Name = "SelectableCard";
            this.Size = new System.Drawing.Size(150, 60);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}