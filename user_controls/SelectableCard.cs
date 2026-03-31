using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace library.user_controls
{
    public partial class SelectableCard : UserControl
    {
        private bool _isSelected = false;
        private int _itemId;
        private string _itemName;

        /// <summary>
        /// Gets or sets the ID of the item
        /// </summary>
        public int ItemId
        {
            get { return _itemId; }
            set { _itemId = value; }
        }

        /// <summary>
        /// Gets or sets the name of the item
        /// </summary>
        public string ItemName
        {
            get { return _itemName; }
            set
            {
                _itemName = value;
                lblItemName.Text = value;
            }
        }

        /// <summary>
        /// Gets or sets whether the card is selected
        /// </summary>
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                _isSelected = value;
                UpdateAppearance();
            }
        }

        /// <summary>
        /// Occurs when the card is clicked
        /// </summary>
        public event EventHandler CardClicked;

        public SelectableCard()
        {
            InitializeComponent();
            SetupControl();
        }

        /// <summary>
        /// Sets up the initial appearance of the control
        /// </summary>
        private void SetupControl()
        {
            this.BackColor = Color.FromArgb(65, 75, 80);
            this.ForeColor = Color.FromArgb(211, 198, 170);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Cursor = Cursors.Hand;
            this.Padding = new Padding(10);
            this.Size = new Size(150, 60);

            this.Click += SelectableCard_Click;
            lblItemName.Click += SelectableCard_Click;
        }

        /// <summary>
        /// Updates the appearance based on selection state
        /// </summary>
        private void UpdateAppearance()
        {
            if (_isSelected)
            {
                this.BackColor = Color.FromArgb(60, 72, 65);
                this.BorderStyle = BorderStyle.Fixed3D;
            }
            else
            {
                this.BackColor = Color.FromArgb(65, 75, 80);
                this.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        /// <summary>
        /// Handles the click event for the card
        /// </summary>
        private void SelectableCard_Click(object sender, EventArgs e)
        {
            _isSelected = true;
            UpdateAppearance();
            CardClicked?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Deselects the card
        /// </summary>
        public void Deselect()
        {
            _isSelected = false;
            UpdateAppearance();
        }
    }
}