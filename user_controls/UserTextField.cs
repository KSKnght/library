using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace library.user_controls
{
    public partial class UserTextField : UserControl
    {
        public event EventHandler ValueChanged;

        public UserTextField()
        {
            InitializeComponent();
        }

        // Label text property
        public string Title
        {
            get => FieldLabel.Text;
            set => FieldLabel.Text = value;
        }

        // TextBox value property
        public string Value
        {
            get => FieldTextBox.Text;
            set => FieldTextBox.Text = value;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
