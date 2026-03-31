using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using library.backend.Models;
using library.backend.DTOs;

namespace library.backend
{
    internal class DatabaseHelper
    {
        private string _connectionString;

        public DatabaseHelper()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["ActivityDatabase"].ConnectionString;
        }

        // ===== AUTHOR CRUD =====
        public List<Author> GetAllAuthors()
        {
            var authors = new List<Author>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT id, name FROM author";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        authors.Add(new Author
                        {
                            Id = (int)reader["id"],
                            Name = reader["name"].ToString()
                        });
                    }
                }
            }
            return authors;
        }

        public Author GetAuthorById(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT id, name FROM author WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Author
                        {
                            Id = (int)reader["id"],
                            Name = reader["name"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void AddAuthor(Author author)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO author (name) VALUES (@name)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", author.Name ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateAuthor(Author author)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "UPDATE author SET name = @name WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", author.Name ?? "");
                cmd.Parameters.AddWithValue("@id", author.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteAuthor(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM author WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===== GENRE CRUD =====
        public List<Genre> GetAllGenres()
        {
            var genres = new List<Genre>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT id, genreName FROM genre";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        genres.Add(new Genre
                        {
                            Id = (int)reader["id"],
                            GenreName = reader["genreName"].ToString()
                        });
                    }
                }
            }
            return genres;
        }

        public Genre GetGenreById(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT id, genreName FROM genre WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Genre
                        {
                            Id = (int)reader["id"],
                            GenreName = reader["genreName"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void AddGenre(Genre genre)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO genre (genreName) VALUES (@genreName)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@genreName", genre.GenreName ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateGenre(Genre genre)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "UPDATE genre SET genreName = @genreName WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@genreName", genre.GenreName ?? "");
                cmd.Parameters.AddWithValue("@id", genre.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteGenre(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM genre WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===== BOOK CRUD =====
        public List<BookDto> GetAllBooks()
        {
            var books = new List<BookDto>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT b.id, b.title, b.authorId, b.genreId, 
                                COALESCE(a.name, '') as authorName, 
                                COALESCE(g.genreName, '') as genreName
                                FROM book b
                                LEFT JOIN author a ON b.authorId = a.id
                                LEFT JOIN genre g ON b.genreId = g.id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new BookDto
                        {
                            Id = (int)reader["id"],
                            Title = reader["title"].ToString(),
                            AuthorId = reader["authorId"] == DBNull.Value ? (int?)null : (int)reader["authorId"],
                            GenreId = reader["genreId"] == DBNull.Value ? (int?)null : (int)reader["genreId"],
                            AuthorName = reader["authorName"].ToString(),
                            GenreName = reader["genreName"].ToString()
                        });
                    }
                }
            }
            return books;
        }

        public BookDto GetBookById(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT b.id, b.title, b.authorId, b.genreId, 
                                COALESCE(a.name, '') as authorName, 
                                COALESCE(g.genreName, '') as genreName
                                FROM book b
                                LEFT JOIN author a ON b.authorId = a.id
                                LEFT JOIN genre g ON b.genreId = g.id
                                WHERE b.id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BookDto
                        {
                            Id = (int)reader["id"],
                            Title = reader["title"].ToString(),
                            AuthorId = reader["authorId"] == DBNull.Value ? (int?)null : (int)reader["authorId"],
                            GenreId = reader["genreId"] == DBNull.Value ? (int?)null : (int)reader["genreId"],
                            AuthorName = reader["authorName"].ToString(),
                            GenreName = reader["genreName"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void AddBook(Book book)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO book (title, authorId, genreId) VALUES (@title, @authorId, @genreId)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", book.Title ?? "");
                cmd.Parameters.AddWithValue("@authorId", (object)book.AuthorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@genreId", (object)book.GenreId ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateBook(Book book)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "UPDATE book SET title = @title, authorId = @authorId, genreId = @genreId WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", book.Title ?? "");
                cmd.Parameters.AddWithValue("@authorId", (object)book.AuthorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@genreId", (object)book.GenreId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", book.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBook(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM book WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===== STUDENT CRUD =====
        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT id, name, email, number FROM students";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = (int)reader["id"],
                            Name = reader["name"].ToString(),
                            Email = reader["email"].ToString(),
                            Number = reader["number"].ToString()
                        });
                    }
                }
            }
            return students;
        }

        public Student GetStudentById(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "SELECT id, name, email, number FROM students WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Student
                        {
                            Id = (int)reader["id"],
                            Name = reader["name"].ToString(),
                            Email = reader["email"].ToString(),
                            Number = reader["number"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void AddStudent(Student student)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO students (name, email, number) VALUES (@name, @email, @number)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", student.Name ?? "");
                cmd.Parameters.AddWithValue("@email", student.Email ?? "");
                cmd.Parameters.AddWithValue("@number", student.Number ?? "");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStudent(Student student)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "UPDATE students SET name = @name, email = @email, number = @number WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", student.Name ?? "");
                cmd.Parameters.AddWithValue("@email", student.Email ?? "");
                cmd.Parameters.AddWithValue("@number", student.Number ?? "");
                cmd.Parameters.AddWithValue("@id", student.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM students WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===== BORROW CRUD =====
        public List<BorrowDto> GetAllBorrows()
        {
            var borrows = new List<BorrowDto>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT b.id, b.dateBorrowed, b.dateDue, b.dateReturn, 
                                b.studentId, b.bookId,
                                COALESCE(s.name, '') as studentName,
                                COALESCE(bk.title, '') as bookTitle
                                FROM borrow b
                                LEFT JOIN students s ON b.studentId = s.id
                                LEFT JOIN book bk ON b.bookId = bk.id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        borrows.Add(new BorrowDto
                        {
                            Id = (int)reader["id"],
                            DateBorrowed = reader["dateBorrowed"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateBorrowed"],
                            DateDue = reader["dateDue"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateDue"],
                            DateReturn = reader["dateReturn"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateReturn"],
                            StudentId = reader["studentId"] == DBNull.Value ? (int?)null : (int)reader["studentId"],
                            BookId = reader["bookId"] == DBNull.Value ? (int?)null : (int)reader["bookId"],
                            StudentName = reader["studentName"].ToString(),
                            BookTitle = reader["bookTitle"].ToString()
                        });
                    }
                }
            }
            return borrows;
        }

        public BorrowDto GetBorrowById(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT b.id, b.dateBorrowed, b.dateDue, b.dateReturn, 
                                b.studentId, b.bookId,
                                COALESCE(s.name, '') as studentName,
                                COALESCE(bk.title, '') as bookTitle
                                FROM borrow b
                                LEFT JOIN students s ON b.studentId = s.id
                                LEFT JOIN book bk ON b.bookId = bk.id
                                WHERE b.id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BorrowDto
                        {
                            Id = (int)reader["id"],
                            DateBorrowed = reader["dateBorrowed"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateBorrowed"],
                            DateDue = reader["dateDue"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateDue"],
                            DateReturn = reader["dateReturn"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateReturn"],
                            StudentId = reader["studentId"] == DBNull.Value ? (int?)null : (int)reader["studentId"],
                            BookId = reader["bookId"] == DBNull.Value ? (int?)null : (int)reader["bookId"],
                            StudentName = reader["studentName"].ToString(),
                            BookTitle = reader["bookTitle"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void AddBorrow(Borrow borrow)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "INSERT INTO borrow (dateBorrowed, dateDue, dateReturn, studentId, bookId) VALUES (@dateBorrowed, @dateDue, @dateReturn, @studentId, @bookId)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@dateBorrowed", (object)borrow.DateBorrowed ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@dateDue", (object)borrow.DateDue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@dateReturn", (object)borrow.DateReturn ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@studentId", (object)borrow.StudentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bookId", (object)borrow.BookId ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateBorrow(Borrow borrow)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "UPDATE borrow SET dateBorrowed = @dateBorrowed, dateDue = @dateDue, dateReturn = @dateReturn, studentId = @studentId, bookId = @bookId WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@dateBorrowed", (object)borrow.DateBorrowed ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@dateDue", (object)borrow.DateDue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@dateReturn", (object)borrow.DateReturn ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@studentId", (object)borrow.StudentId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@bookId", (object)borrow.BookId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", borrow.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteBorrow(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = "DELETE FROM borrow WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===== SPECIAL QUERIES =====
        public List<BorrowDto> GetPendingBorrows()
        {
            var borrows = new List<BorrowDto>();
            using (MySqlConnection conn = new MySqlConnection(_connectionString))
            {
                string query = @"SELECT b.id, b.dateBorrowed, b.dateDue, b.dateReturn, 
                                b.studentId, b.bookId,
                                COALESCE(s.name, '') as studentName,
                                COALESCE(bk.title, '') as bookTitle
                                FROM borrow b
                                LEFT JOIN students s ON b.studentId = s.id
                                LEFT JOIN book bk ON b.bookId = bk.id
                                WHERE b.dateReturn IS NULL";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        borrows.Add(new BorrowDto
                        {
                            Id = (int)reader["id"],
                            DateBorrowed = reader["dateBorrowed"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateBorrowed"],
                            DateDue = reader["dateDue"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateDue"],
                            DateReturn = reader["dateReturn"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["dateReturn"],
                            StudentId = reader["studentId"] == DBNull.Value ? (int?)null : (int)reader["studentId"],
                            BookId = reader["bookId"] == DBNull.Value ? (int?)null : (int)reader["bookId"],
                            StudentName = reader["studentName"].ToString(),
                            BookTitle = reader["bookTitle"].ToString()
                        });
                    }
                }
            }
            return borrows;
        }
    }
}
