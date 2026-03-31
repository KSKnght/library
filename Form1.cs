using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using library.backend;
using library.backend.Models;
using library.backend.DTOs;
using library.user_controls;

namespace library
{
    /// <summary>
    /// Enum to define the mode of the form
    /// </summary>
    public enum FormMode
    {
        AddBook,
        EditBook,
        AddStudent,
        EditStudent
    }

    public partial class Form1 : Form
    {
        private FormMode _formMode;
        private int _entityId = -1;
        private DatabaseHelper _dbHelper;
        private int? _selectedAuthorId = null;
        private int? _selectedGenreId = null;
        private SelectableCard _selectedAuthorCard = null;
        private SelectableCard _selectedGenreCard = null;

        /// <summary>
        /// Default constructor - should not be used directly
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            _formMode = FormMode.AddBook;
            _dbHelper = new DatabaseHelper();
            InitializeForm();
        }

        /// <summary>
        /// Constructor for Add/Edit Book or Add/Edit Student
        /// </summary>
        /// <param name="mode">The form mode (AddBook, EditBook, AddStudent, EditStudent)</param>
        public Form1(FormMode mode) : this()
        {
            _formMode = mode;
            InitializeForm();
        }

        /// <summary>
        /// Constructor for Edit mode with entity ID
        /// </summary>
        /// <param name="mode">The form mode (EditBook or EditStudent)</param>
        /// <param name="entityId">The ID of the entity to edit</param>
        public Form1(FormMode mode, int entityId) : this(mode)
        {
            _entityId = entityId;
            InitializeForm();
            LoadEntityData(entityId);
        }

        /// <summary>
        /// Initializes the form based on the current mode
        /// </summary>
        private void InitializeForm()
        {
            switch (_formMode)
            {
                case FormMode.AddBook:
                    InitializeAddBookForm();
                    break;
                case FormMode.EditBook:
                    InitializeEditBookForm();
                    break;
                case FormMode.AddStudent:
                    InitializeAddStudentForm();
                    break;
                case FormMode.EditStudent:
                    InitializeEditStudentForm();
                    break;
            }

            AttachButtonEvents();
        }

        /// <summary>
        /// Initializes the form for adding a new book
        /// </summary>
        private void InitializeAddBookForm()
        {
            lblName.Text = "Add Book";
            btnSubmit.Text = "Add Book";

            // Configure text fields for book
            userTextField1.Title = "Title";
            userTextField2.Title = "Author";
            userTextField3.Title = "Genre";
            userTextField4.Visible = false;
            userTextField5.Visible = false;
            userTextField6.Visible = false;

            // Show author and genre selection panels
            panel1.Visible = true;
            panel2.Visible = true;
            tableLayoutPanel1.Visible = true;

            // Load authors and genres
            LoadAuthorsAndGenres();
        }

        /// <summary>
        /// Initializes the form for editing an existing book
        /// </summary>
        private void InitializeEditBookForm()
        {
            lblName.Text = "Edit Book";
            btnSubmit.Text = "Update Book";

            // Configure text fields for book
            userTextField1.Title = "Title";
            userTextField2.Title = "Author";
            userTextField3.Title = "Genre";
            userTextField4.Visible = false;
            userTextField5.Visible = false;
            userTextField6.Visible = false;

            // Show author and genre selection panels
            panel1.Visible = true;
            panel2.Visible = true;
            tableLayoutPanel1.Visible = true;

            // Load authors and genres
            LoadAuthorsAndGenres();
        }

        /// <summary>
        /// Initializes the form for adding a new student
        /// </summary>
        private void InitializeAddStudentForm()
        {
            lblName.Text = "Add Student";
            btnSubmit.Text = "Add Student";

            // Configure text fields for student
            userTextField1.Title = "Name";
            userTextField2.Title = "Email";
            userTextField3.Title = "Phone Number";
            userTextField4.Visible = false;
            userTextField5.Visible = false;
            userTextField6.Visible = false;

            // Hide author and genre selection panels
            panel1.Visible = false;
            panel2.Visible = false;
            tableLayoutPanel1.Visible = false;
        }

        /// <summary>
        /// Initializes the form for editing an existing student
        /// </summary>
        private void InitializeEditStudentForm()
        {
            lblName.Text = "Edit Student";
            btnSubmit.Text = "Update Student";

            // Configure text fields for student
            userTextField1.Title = "Name";
            userTextField2.Title = "Email";
            userTextField3.Title = "Phone Number";
            userTextField4.Visible = false;
            userTextField5.Visible = false;
            userTextField6.Visible = false;

            // Hide author and genre selection panels
            panel1.Visible = false;
            panel2.Visible = false;
            tableLayoutPanel1.Visible = false;
        }

        /// <summary>
        /// Loads authors and genres into the selection panels
        /// </summary>
        private void LoadAuthorsAndGenres()
        {
            try
            {
                // Clear existing controls
                flpAuthorList.Controls.Clear();
                flpGenreList.Controls.Clear();

                // Load authors
                List<Author> authors = _dbHelper.GetAllAuthors();
                foreach (Author author in authors)
                {
                    SelectableCard card = new SelectableCard
                    {
                        ItemId = author.Id,
                        ItemName = author.Name,
                        Margin = new Padding(5)
                    };

                    card.CardClicked += (sender, e) =>
                    {
                        // Deselect previous author card
                        if (_selectedAuthorCard != null)
                        {
                            _selectedAuthorCard.Deselect();
                        }

                        // Select new author card
                        _selectedAuthorCard = card;
                        _selectedAuthorId = card.ItemId;
                        userTextField2.Value = card.ItemName;
                    };

                    flpAuthorList.Controls.Add(card);
                }

                // Load genres
                List<Genre> genres = _dbHelper.GetAllGenres();
                foreach (Genre genre in genres)
                {
                    SelectableCard card = new SelectableCard
                    {
                        ItemId = genre.Id,
                        ItemName = genre.GenreName,
                        Margin = new Padding(5)
                    };

                    card.CardClicked += (sender, e) =>
                    {
                        // Deselect previous genre card
                        if (_selectedGenreCard != null)
                        {
                            _selectedGenreCard.Deselect();
                        }

                        // Select new genre card
                        _selectedGenreCard = card;
                        _selectedGenreId = card.ItemId;
                        userTextField3.Value = card.ItemName;
                    };

                    flpGenreList.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading authors and genres: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads entity data into the form for editing
        /// </summary>
        /// <param name="entityId">The ID of the entity to load</param>
        private void LoadEntityData(int entityId)
        {
            switch (_formMode)
            {
                case FormMode.EditBook:
                    LoadBookData(entityId);
                    break;
                case FormMode.EditStudent:
                    LoadStudentData(entityId);
                    break;
            }
        }

        /// <summary>
        /// Loads book data from database
        /// </summary>
        private void LoadBookData(int bookId)
        {
            try
            {
                BookDto book = _dbHelper.GetBookById(bookId);
                if (book != null)
                {
                    userTextField1.Value = book.Title;
                    _selectedAuthorId = book.AuthorId;
                    _selectedGenreId = book.GenreId;

                    // Select the correct cards
                    foreach (SelectableCard card in flpAuthorList.Controls.OfType<SelectableCard>())
                    {
                        if (card.ItemId == _selectedAuthorId)
                        {
                            card.IsSelected = true;
                            _selectedAuthorCard = card;
                            userTextField2.Value = card.ItemName;
                        }
                    }

                    foreach (SelectableCard card in flpGenreList.Controls.OfType<SelectableCard>())
                    {
                        if (card.ItemId == _selectedGenreId)
                        {
                            card.IsSelected = true;
                            _selectedGenreCard = card;
                            userTextField3.Value = card.ItemName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading book data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads student data from database
        /// </summary>
        private void LoadStudentData(int studentId)
        {
            try
            {
                Student student = _dbHelper.GetStudentById(studentId);
                if (student != null)
                {
                    userTextField1.Value = student.Name;
                    userTextField2.Value = student.Email;
                    userTextField3.Value = student.Number;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Attaches button event handlers
        /// </summary>
        private void AttachButtonEvents()
        {
            btnSubmit.Click -= BtnSubmit_Click;
            btnCancel.Click -= BtnCancel_Click;
            btnSubmit.Click += BtnSubmit_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        /// <summary>
        /// Handles the Submit button click event
        /// </summary>
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            switch (_formMode)
            {
                case FormMode.AddBook:
                    AddBook();
                    break;
                case FormMode.EditBook:
                    UpdateBook();
                    break;
                case FormMode.AddStudent:
                    AddStudent();
                    break;
                case FormMode.EditStudent:
                    UpdateStudent();
                    break;
            }
        }

        /// <summary>
        /// Handles the Cancel button click event
        /// </summary>
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Validates the input fields
        /// </summary>
        private bool ValidateInputs(bool isBook)
        {
            if (isBook)
            {
                if (string.IsNullOrWhiteSpace(userTextField1.Value))
                {
                    MessageBox.Show("Please enter a book title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Check if author is selected or entered
                if (_selectedAuthorId == null && string.IsNullOrWhiteSpace(userTextField2.Value))
                {
                    MessageBox.Show("Please select an author or enter a new author name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Check if genre is selected or entered
                if (_selectedGenreId == null && string.IsNullOrWhiteSpace(userTextField3.Value))
                {
                    MessageBox.Show("Please select a genre or enter a new genre name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(userTextField1.Value))
                {
                    MessageBox.Show("Please enter a student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(userTextField2.Value))
                {
                    MessageBox.Show("Please enter a student email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(userTextField3.Value))
                {
                    MessageBox.Show("Please enter a phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Creates or retrieves the author ID. If the author is not selected, creates a new author.
        /// </summary>
        /// <returns>The author ID</returns>
        private int? CreateOrGetAuthorId()
        {
            try
            {
                // If an author is selected from the cards, use that ID
                if (_selectedAuthorId.HasValue)
                {
                    return _selectedAuthorId;
                }

                // If no author is selected but the text field has a value, create a new author
                if (!string.IsNullOrWhiteSpace(userTextField2.Value))
                {
                    var newAuthor = new Author { Name = userTextField2.Value };
                    _dbHelper.AddAuthor(newAuthor);

                    // Retrieve the newly created author to get its ID
                    List<Author> authors = _dbHelper.GetAllAuthors();
                    Author createdAuthor = authors.FirstOrDefault(a => a.Name == userTextField2.Value);

                    if (createdAuthor != null)
                    {
                        return createdAuthor.Id;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating author: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Creates or retrieves the genre ID. If the genre is not selected, creates a new genre.
        /// </summary>
        /// <returns>The genre ID</returns>
        private int? CreateOrGetGenreId()
        {
            try
            {
                // If a genre is selected from the cards, use that ID
                if (_selectedGenreId.HasValue)
                {
                    return _selectedGenreId;
                }

                // If no genre is selected but the text field has a value, create a new genre
                if (!string.IsNullOrWhiteSpace(userTextField3.Value))
                {
                    var newGenre = new Genre { GenreName = userTextField3.Value };
                    _dbHelper.AddGenre(newGenre);

                    // Retrieve the newly created genre to get its ID
                    List<Genre> genres = _dbHelper.GetAllGenres();
                    Genre createdGenre = genres.FirstOrDefault(g => g.GenreName == userTextField3.Value);

                    if (createdGenre != null)
                    {
                        return createdGenre.Id;
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating genre: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Adds a new book to the database
        /// </summary>
        private void AddBook()
        {
            if (!ValidateInputs(true))
            {
                return;
            }

            try
            {
                // Create or get author ID
                int? authorId = CreateOrGetAuthorId();
                if (authorId == null)
                {
                    MessageBox.Show("Failed to create or retrieve author.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create or get genre ID
                int? genreId = CreateOrGetGenreId();
                if (genreId == null)
                {
                    MessageBox.Show("Failed to create or retrieve genre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var book = new Book
                {
                    Title = userTextField1.Value,
                    AuthorId = authorId,
                    GenreId = genreId
                };

                _dbHelper.AddBook(book);
                MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates an existing book in the database
        /// </summary>
        private void UpdateBook()
        {
            if (!ValidateInputs(true))
            {
                return;
            }

            try
            {
                // Create or get author ID
                int? authorId = CreateOrGetAuthorId();
                if (authorId == null)
                {
                    MessageBox.Show("Failed to create or retrieve author.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create or get genre ID
                int? genreId = CreateOrGetGenreId();
                if (genreId == null)
                {
                    MessageBox.Show("Failed to create or retrieve genre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var book = new Book
                {
                    Id = _entityId,
                    Title = userTextField1.Value,
                    AuthorId = authorId,
                    GenreId = genreId
                };

                _dbHelper.UpdateBook(book);
                MessageBox.Show("Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Adds a new student to the database
        /// </summary>
        private void AddStudent()
        {
            if (!ValidateInputs(false))
            {
                return;
            }

            try
            {
                var student = new Student
                {
                    Name = userTextField1.Value,
                    Email = userTextField2.Value,
                    Number = userTextField3.Value
                };

                _dbHelper.AddStudent(student);
                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates an existing student in the database
        /// </summary>
        private void UpdateStudent()
        {
            if (!ValidateInputs(false))
            {
                return;
            }

            try
            {
                var student = new Student
                {
                    Id = _entityId,
                    Name = userTextField1.Value,
                    Email = userTextField2.Value,
                    Number = userTextField3.Value
                };

                _dbHelper.UpdateStudent(student);
                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Gets the selected author ID from the author list
        /// </summary>
        private int? GetSelectedAuthorId()
        {
            return _selectedAuthorId;
        }

        /// <summary>
        /// Gets the selected genre ID from the genre list
        /// </summary>
        private int? GetSelectedGenreId()
        {
            return _selectedGenreId;
        }
    }
}
