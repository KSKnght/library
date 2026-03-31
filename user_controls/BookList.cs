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
    public partial class BookList : UserControl
    {
        private int _bookId;
        private string _title;
        private string _author;
        private string _genre;

        public event EventHandler BookSelected;

        public BookList()
        {
            InitializeComponent();
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            this.Click += (s, e) => OnBookSelected(e);
            WireUpControlsRecursive(this);
        }

        private void WireUpControlsRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.Click += (s, e) => OnBookSelected(e);
                WireUpControlsRecursive(control);
            }
        }

        protected virtual void OnBookSelected(EventArgs e)
        {
            BookSelected?.Invoke(this, e);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BookId
        {
            get => _bookId;
            set { _bookId = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string BookTitle
        {
            get => _title;
            set { _title = value; lblTitle.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string BookAuthor
        {
            get => _author;
            set { _author = value; lblAuthor.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string BookGenre
        {
            get => _genre;
            set { _genre = value; lblGenre.Text = value; }
        }
    }
}
