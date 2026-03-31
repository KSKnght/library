using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace library.user_controls
{
    public partial class StudentList : UserControl
    {
        private string _name;
        private string _email;
        private string _number;

        public event EventHandler RowClicked;
        public StudentList()
        {
            InitializeComponent();
        }

        private void WireUpEvents()
        {
            this.Click += (s, e) => OnRowClicked(e);
            WireUpControlsRecursive(this);
        }

        private void WireUpControlsRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.Click += (s, e) => OnRowClicked(e);
                WireUpControlsRecursive(control);
            }
        }

        protected virtual void OnRowClicked(EventArgs e)
        {
            RowClicked?.Invoke(this, e);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string StudentName
        {
            get => _name;
            set { _name = value; lblName.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string StudentEmail
        {
            get => _email;
            set { _email = value; lblEmail.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string StudentNumber
        {
            get => _number;
            set { _number = value; lblNumber.Text = value; }
        }
    }
}
