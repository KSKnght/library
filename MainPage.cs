using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using library.user_controls;

namespace library
{
    public partial class MainPage : Form
    {
        private backend.DatabaseHelper _dbHelper;
        private List<backend.DTOs.BookDto> _allBooks;
        private List<backend.Models.Student> _allStudents;
        private int? _selectedBookId = null;

        public MainPage()
        {
            InitializeComponent();
            _dbHelper = new backend.DatabaseHelper();
            _allBooks = new List<backend.DTOs.BookDto>();
            _allStudents = new List<backend.Models.Student>();
            AttachTabEvents();
            AttachTableEvents();
            AttachSearchEvents();
            LoadAllTableData();
            ShowBorrowTab();
        }

        /// <summary>
        /// Attaches click events to all tab buttons
        /// </summary>
        private void AttachTabEvents()
        {
            btnTabBorrow.Click += BtnTabBorrow_Click;
            btnTabLibrary.Click += BtnTabLibrary_Click;
            btnTabStudents.Click += BtnTabStudents_Click;
            btnTabPending.Click += BtnTabPending_Click;
            btnAddBook.Click += BtnAddBook_Click;
            btnAddStudent.Click += BtnAddStudent_Click;
            btnBorrowConfirm.Click += BtnBorrowConfirm_Click;
            btnBorrowDiscard.Click += BtnBorrowDiscard_Click;
        }

        /// <summary>
        /// Attaches click events to table cells for edit functionality
        /// </summary>
        private void AttachTableEvents()
        {
            dgvLibrary.CellClick += DgvLibrary_CellClick;
            dgvStudent.CellClick += DgvStudent_CellClick;
            dgvPending.CellClick += DgvPending_CellClick;
        }

        /// <summary>
        /// Attaches text changed events to search bars
        /// </summary>
        private void AttachSearchEvents()
        {
            tbTableSearch.TextChanged += TbTableSearch_TextChanged;
            textBox1.TextChanged += TextBox1_TextChanged;
        }

        /// <summary>
        /// Handles search bar text changes in the borrow tab
        /// </summary>
        private void TbTableSearch_TextChanged(object sender, EventArgs e)
        {
            FilterBorrowBooks(tbTableSearch.Text);
        }

        /// <summary>
        /// Handles search bar text changes for Library, Students, and Pending tabs
        /// </summary>
        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            // Determine which tab is active and apply the appropriate filter
            if (dgvLibrary.Visible)
            {
                FilterLibraryBooks(textBox1.Text);
            }
            else if (dgvStudent.Visible)
            {
                FilterStudents(textBox1.Text);
            }
            else if (dgvPending.Visible)
            {
                FilterPendingBorrows(textBox1.Text);
            }
        }

        /// <summary>
        /// Filters the Library table based on search text (title, author, or genre)
        /// </summary>
        private void FilterLibraryBooks(string searchText)
        {
            try
            {
                dgvLibrary.Rows.Clear();
                List<backend.DTOs.BookDto> books = _dbHelper.GetAllBooks();

                // Filter books based on search text
                var filteredBooks = books.Where(b =>
                    b.Title.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.AuthorName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.GenreName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();

                // Add filtered books to the DataGridView
                foreach (var book in filteredBooks)
                {
                    int rowIndex = dgvLibrary.Rows.Add(
                        book.Title,
                        book.AuthorName,
                        book.GenreName,
                        "Edit"
                    );

                    dgvLibrary.Rows[rowIndex].Tag = book.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering library data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Filters the Students table based on search text (name, email, or phone number)
        /// </summary>
        private void FilterStudents(string searchText)
        {
            try
            {
                dgvStudent.Rows.Clear();
                List<backend.Models.Student> students = _dbHelper.GetAllStudents();

                // Filter students based on search text
                var filteredStudents = students.Where(s =>
                    s.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Email.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Number.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();

                // Add filtered students to the DataGridView
                foreach (var student in filteredStudents)
                {
                    int rowIndex = dgvStudent.Rows.Add(
                        student.Name,
                        student.Email,
                        student.Number,
                        "Edit"
                    );

                    dgvStudent.Rows[rowIndex].Tag = student.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering student data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Filters the Pending table based on search text (book title or student name)
        /// </summary>
        private void FilterPendingBorrows(string searchText)
        {
            try
            {
                dgvPending.Rows.Clear();
                List<backend.DTOs.BorrowDto> pendingBorrows = _dbHelper.GetPendingBorrows();

                // Filter to show only borrows without a return date
                var unreturned = pendingBorrows.Where(b => b.DateReturn == null).ToList();

                // Further filter by search text (book title or student name)
                var filteredBorrows = unreturned.Where(b =>
                    b.BookTitle.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.StudentName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();

                // Add filtered borrows to the DataGridView
                foreach (var borrow in filteredBorrows)
                {
                    int rowIndex = dgvPending.Rows.Add(
                        borrow.BookTitle,
                        borrow.StudentName,
                        borrow.DateDue?.ToString("yyyy-MM-dd") ?? "N/A",
                        "Return"
                    );

                    dgvPending.Rows[rowIndex].Tag = borrow.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering pending data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles cell click events in the Library DataGridView
        /// </summary>
        private void DgvLibrary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is in the Action column (index 3)
            if (e.RowIndex >= 0 && e.ColumnIndex == 3)
            {
                int bookId = (int)dgvLibrary.Rows[e.RowIndex].Tag;
                EditBook(bookId);
            }
        }

        /// <summary>
        /// Handles cell click events in the Student DataGridView
        /// </summary>
        private void DgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is in the Action column (index 3)
            if (e.RowIndex >= 0 && e.ColumnIndex == 3)
            {
                int studentId = (int)dgvStudent.Rows[e.RowIndex].Tag;
                EditStudent(studentId);
            }
        }

        /// <summary>
        /// Handles cell click events in the Pending DataGridView
        /// </summary>
        private void DgvPending_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is in the Action column (index 3)
            if (e.RowIndex >= 0 && e.ColumnIndex == 3)
            {
                int borrowId = (int)dgvPending.Rows[e.RowIndex].Tag;
                ReturnBook(borrowId);
            }
        }

        /// <summary>
        /// Opens the edit form for a book
        /// </summary>
        private void EditBook(int bookId)
        {
            Form1 editBookForm = new Form1(FormMode.EditBook, bookId);
            editBookForm.FormClosed += (s, args) => RefreshAllTableData();
            editBookForm.ShowDialog();
        }

        /// <summary>
        /// Opens the edit form for a student
        /// </summary>
        private void EditStudent(int studentId)
        {
            Form1 editStudentForm = new Form1(FormMode.EditStudent, studentId);
            editStudentForm.FormClosed += (s, args) => RefreshAllTableData();
            editStudentForm.ShowDialog();
        }

        /// <summary>
        /// Handles the return book functionality for pending borrows
        /// </summary>
        private void ReturnBook(int borrowId)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Mark this book as returned?",
                    "Return Book",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Get the borrow record to update
                    backend.DTOs.BorrowDto borrowDto = _dbHelper.GetBorrowById(borrowId);

                    if (borrowDto == null)
                    {
                        MessageBox.Show("Book record not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Create a Borrow object with the return date set to today
                    var borrow = new backend.Models.Borrow
                    {
                        Id = borrowId,
                        StudentId = borrowDto.StudentId ?? 0,
                        BookId = borrowDto.BookId ?? 0,
                        DateBorrowed = borrowDto.DateBorrowed,
                        DateDue = borrowDto.DateDue,
                        DateReturn = DateTime.Now  // Set return date to current date
                    };

                    // Update the borrow record in the database
                    _dbHelper.UpdateBorrow(borrow);

                    MessageBox.Show("Book return recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the pending table to remove the returned book
                    LoadPendingTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning book: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles book selection from the borrow tab
        /// </summary>
        private void BorrowBookSelected(int bookId, string bookTitle, string authorName, string genreName)
        {
            foreach (DataGridViewRow row in dgvBorrowList.Rows)
            {
                if (row.Tag != null && row.Tag is int && (int)row.Tag == bookId)
                {
                    MessageBox.Show($"'{bookTitle}' is already in the borrow list.", "Duplicate Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int rowIndex = dgvBorrowList.Rows.Add(bookTitle, genreName, authorName);
            dgvBorrowList.Rows[rowIndex].Tag = bookId;
        }

        private void PopulateBorrowStudentCombo()
        {
            try
            {
                cbBorrowStudent.Items.Clear();
                _allStudents = _dbHelper.GetAllStudents();

                // Add default item
                cbBorrowStudent.Items.Add("-- Select Student --");

                // Add student names
                foreach (var student in _allStudents)
                {
                    int index = cbBorrowStudent.Items.Add(student.Name);
                    // Store the student object in the Tag for later retrieval
                    cbBorrowStudent.Items[index] = new ComboBoxItem { Text = student.Name, Value = student };
                }

                // Set default selection
                cbBorrowStudent.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error populating student combo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the Confirm Borrow button click event
        /// </summary>
        private void BtnBorrowConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (dgvBorrowList.Rows.Count == 0)
                {
                    MessageBox.Show("Please select at least one book to borrow.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbBorrowStudent.SelectedIndex <= 0)
                {
                    MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpBorrowDueDate.Value <= DateTime.Now)
                {
                    MessageBox.Show("Due date must be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get selected student
                var selectedItem = cbBorrowStudent.SelectedItem as ComboBoxItem;
                if (selectedItem == null)
                {
                    MessageBox.Show("Invalid student selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var selectedStudent = selectedItem.Value as backend.Models.Student;
                if (selectedStudent == null)
                {
                    MessageBox.Show("Invalid student selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Loop through all books in the DataGridView and create borrow records
                int borrowCount = 0;
                foreach (DataGridViewRow row in dgvBorrowList.Rows)
                {
                    // Skip if Tag is null or not an integer
                    if (row.Tag == null || !(row.Tag is int))
                    {
                        continue;
                    }

                    int bookId = (int)row.Tag;

                    // Create borrow record for each book
                    var borrow = new backend.Models.Borrow
                    {
                        StudentId = selectedStudent.Id,
                        BookId = bookId,
                        DateBorrowed = DateTime.Now,
                        DateDue = dtpBorrowDueDate.Value,
                        DateReturn = null
                    };

                    _dbHelper.AddBorrow(borrow);
                    borrowCount++;
                }

                // Validate that at least one book was processed
                if (borrowCount == 0)
                {
                    MessageBox.Show("No valid books found to borrow.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Show success message with count
                if (borrowCount == 1)
                {
                    MessageBox.Show("1 book borrowed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"{borrowCount} books borrowed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Clear the form
                ClearBorrowForm();
                RefreshAllTableData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error confirming borrow: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the Discard Borrow button click event
        /// </summary>
        private void BtnBorrowDiscard_Click(object sender, EventArgs e)
        {
            ClearBorrowForm();
        }

        /// <summary>
        /// Clears the borrow form
        /// </summary>
        private void ClearBorrowForm()
        {
            dgvBorrowList.Rows.Clear();
            cbBorrowStudent.SelectedIndex = 0; // Reset to default item
            dtpBorrowDueDate.Value = DateTime.Now.AddDays(14); // Default 14 days
            _selectedBookId = null;
            tbTableSearch.Text = "";
        }

        /// <summary>
        /// Handles the Borrow tab button click event
        /// </summary>
        private void BtnTabBorrow_Click(object sender, EventArgs e)
        {
            ShowBorrowTab();
        }

        /// <summary>
        /// Handles the Library tab button click event
        /// </summary>
        private void BtnTabLibrary_Click(object sender, EventArgs e)
        {
            ShowLibraryTab();
        }

        /// <summary>
        /// Handles the Students tab button click event
        /// </summary>
        private void BtnTabStudents_Click(object sender, EventArgs e)
        {
            ShowStudentsTab();
        }

        /// <summary>
        /// Handles the Pending tab button click event
        /// </summary>
        private void BtnTabPending_Click(object sender, EventArgs e)
        {
            ShowPendingTab();
        }

        /// <summary>
        /// Handles the Add Book button click event
        /// </summary>
        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            Form1 addBookForm = new Form1(FormMode.AddBook);
            addBookForm.FormClosed += (s, args) => RefreshAllTableData();
            addBookForm.ShowDialog();
        }

        /// <summary>
        /// Handles the Add Student button click event
        /// </summary>
        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            Form1 addStudentForm = new Form1(FormMode.AddStudent);
            addStudentForm.FormClosed += (s, args) => RefreshAllTableData();
            addStudentForm.ShowDialog();
        }

        /// <summary>
        /// Displays the Borrow tab and hides other tabs
        /// </summary>
        private void ShowBorrowTab()
        {
            pnlBorrow.Visible = true;
            pnlTable.Visible = false;

            // Load borrow books
            LoadBorrowBooks();

            // Populate student combo
            PopulateBorrowStudentCombo();

            // Set default due date to 14 days from now
            dtpBorrowDueDate.Value = DateTime.Now.AddDays(14);

            // Clear search
            tbTableSearch.Text = "";

            // Update button styling
            UpdateTabButtonStyle(btnTabBorrow);
        }

        /// <summary>
        /// Displays the Library tab and hides other tabs
        /// </summary>
        private void ShowLibraryTab()
        {
            pnlBorrow.Visible = false;
            pnlTable.Visible = true;

            // Show only Library DataGridView
            dgvLibrary.Visible = true;
            dgvStudent.Visible = false;
            dgvPending.Visible = false;

            // Show Add Book, hide Add Student
            btnAddBook.Visible = true;
            btnAddStudent.Visible = false;

            // Load library data
            LoadLibraryTable();

            // Clear search
            textBox1.Text = "";

            // Update button styling
            UpdateTabButtonStyle(btnTabLibrary);
        }

        /// <summary>
        /// Displays the Students tab and hides other tabs
        /// </summary>
        private void ShowStudentsTab()
        {
            pnlBorrow.Visible = false;
            pnlTable.Visible = true;

            // Show only Student DataGridView
            dgvLibrary.Visible = false;
            dgvStudent.Visible = true;
            dgvPending.Visible = false;

            // Hide Add Book, show Add Student
            btnAddBook.Visible = false;
            btnAddStudent.Visible = true;

            // Load student data
            LoadStudentTable();

            // Clear search
            textBox1.Text = "";

            // Update button styling
            UpdateTabButtonStyle(btnTabStudents);
        }

        /// <summary>
        /// Displays the Pending tab and hides other tabs
        /// </summary>
        private void ShowPendingTab()
        {
            pnlBorrow.Visible = false;
            pnlTable.Visible = true;

            // Show only Pending DataGridView
            dgvLibrary.Visible = false;
            dgvStudent.Visible = false;
            dgvPending.Visible = true;

            // Hide both add buttons
            btnAddBook.Visible = false;
            btnAddStudent.Visible = false;

            // Load pending data
            LoadPendingTable();

            // Clear search
            textBox1.Text = "";

            // Update button styling
            UpdateTabButtonStyle(btnTabPending);
        }

        /// <summary>
        /// Updates the visual styling of tab buttons to highlight the active tab
        /// </summary>
        /// <param name="activeButton">The button that represents the active tab</param>
        private void UpdateTabButtonStyle(Button activeButton)
        {
            // Reset all buttons to inactive style
            Color inactiveBackColor = Color.FromArgb(39, 46, 51);
            Color activeBackColor = Color.FromArgb(60, 72, 65);

            btnTabBorrow.BackColor = inactiveBackColor;
            btnTabLibrary.BackColor = inactiveBackColor;
            btnTabStudents.BackColor = inactiveBackColor;
            btnTabPending.BackColor = inactiveBackColor;

            // Set active button style
            activeButton.BackColor = activeBackColor;
        }

        /// <summary>
        /// Loads all table data on form initialization
        /// </summary>
        private void LoadAllTableData()
        {
            try
            {
                LoadLibraryTable();
                LoadStudentTable();
                LoadPendingTable();
                LoadBorrowBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading table data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads book data into the Library DataGridView
        /// </summary>
        private void LoadLibraryTable()
        {
            try
            {
                dgvLibrary.Rows.Clear();
                List<backend.DTOs.BookDto> books = _dbHelper.GetAllBooks();

                foreach (var book in books)
                {
                    int rowIndex = dgvLibrary.Rows.Add(
                        book.Title,
                        book.AuthorName,
                        book.GenreName,
                        "Edit"
                    );

                    dgvLibrary.Rows[rowIndex].Tag = book.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading library data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads student data into the Student DataGridView
        /// </summary>
        private void LoadStudentTable()
        {
            try
            {
                dgvStudent.Rows.Clear();
                List<backend.Models.Student> students = _dbHelper.GetAllStudents();

                foreach (var student in students)
                {
                    int rowIndex = dgvStudent.Rows.Add(
                        student.Name,
                        student.Email,
                        student.Number,
                        "Edit"
                    );

                    dgvStudent.Rows[rowIndex].Tag = student.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads pending borrow data into the Pending DataGridView
        /// </summary>
        private void LoadPendingTable()
        {
            try
            {
                dgvPending.Rows.Clear();
                List<backend.DTOs.BorrowDto> pendingBorrows = _dbHelper.GetPendingBorrows();

                // Filter to show only borrows without a return date
                var unreturned = pendingBorrows.Where(b => b.DateReturn == null).ToList();

                foreach (var borrow in unreturned)
                {
                    int rowIndex = dgvPending.Rows.Add(
                        borrow.BookTitle,
                        borrow.StudentName,
                        borrow.DateDue?.ToString("yyyy-MM-dd") ?? "N/A",
                        "Return"
                    );

                    dgvPending.Rows[rowIndex].Tag = borrow.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading pending data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads available books as BookList cards in the Borrow tab FlowLayoutPanel
        /// Excludes books that are currently being borrowed
        /// </summary>
        private void LoadBorrowBooks()
        {
            try
            {
                flpBookList.Controls.Clear();
                _allBooks = _dbHelper.GetAllBooks();

                // Get all pending borrows (books currently being borrowed)
                List<backend.DTOs.BorrowDto> pendingBorrows = _dbHelper.GetPendingBorrows();
                var borrowedBookIds = pendingBorrows
                    .Where(b => b.DateReturn == null)
                    .Select(b => b.BookId)
                    .ToList();

                foreach (var book in _allBooks)
                {
                    // Skip books that are currently being borrowed
                    if (borrowedBookIds.Contains(book.Id))
                    {
                        continue;
                    }

                    BookList bookCard = new BookList
                    {
                        BookId = book.Id,
                        BookTitle = book.Title,
                        BookAuthor = book.AuthorName,
                        BookGenre = book.GenreName,
                        Margin = new Padding(5)
                    };

                    bookCard.BookSelected += (sender, e) => BorrowBookSelected(book.Id, book.Title, book.AuthorName, book.GenreName);
                    flpBookList.Controls.Add(bookCard);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading borrow books: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Filters the borrow books based on search text (title, author, or genre)
        /// Excludes books that are currently being borrowed
        /// </summary>
        private void FilterBorrowBooks(string searchText)
        {
            try
            {
                flpBookList.Controls.Clear();

                // Get all pending borrows (books currently being borrowed)
                List<backend.DTOs.BorrowDto> pendingBorrows = _dbHelper.GetPendingBorrows();
                var borrowedBookIds = pendingBorrows
                    .Where(b => b.DateReturn == null)
                    .Select(b => b.BookId)
                    .ToList();

                // Filter books based on search text
                var filteredBooks = _allBooks.Where(b =>
                    !borrowedBookIds.Contains(b.Id) && (
                        b.Title.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        b.AuthorName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        b.GenreName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    )
                ).ToList();

                // Add filtered books to the flow layout panel
                foreach (var book in filteredBooks)
                {
                    BookList bookCard = new BookList
                    {
                        BookId = book.Id,
                        BookTitle = book.Title,
                        BookAuthor = book.AuthorName,
                        BookGenre = book.GenreName,
                        Margin = new Padding(5)
                    };

                    bookCard.BookSelected += (sender, e) => BorrowBookSelected(book.Id, book.Title, book.AuthorName, book.GenreName);
                    flpBookList.Controls.Add(bookCard);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering borrow books: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Refreshes all table data
        /// </summary>
        public void RefreshAllTableData()
        {
            try
            {
                LoadLibraryTable();
                LoadStudentTable();
                LoadPendingTable();
                LoadBorrowBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing table data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Helper class for ComboBox items with text and value
    /// </summary>
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public object Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}
