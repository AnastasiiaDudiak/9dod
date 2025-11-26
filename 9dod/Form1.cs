using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace _9dod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ---------------- КЛАС КНИГА ------------------
        public class Book
        {
            public string Title { get; set; }         // Назва книги
            public string Author { get; set; }        // Автор
            public int Year { get; set; }             // Рік видання

            public override string ToString()
            {
                return $"Назва: {Title}, Автор: {Author}, Рік: {Year}";
            }
        }

        // ------------- КЛАС БІБЛІОТЕКА (ІНДЕКСАТОР) ----------------
        public class Library
        {
            private Book[] books;        // Масив для зберігання книг
            public int ErrorCode = 0;    // Код помилки

            public Library(int size)
            {
                books = new Book[size];  // Створюємо масив
            }

            // -------- ІНДЕКСАТОР ----------
            public Book this[int index]
            {
                get
                {
                    if (index < 0 || index >= books.Length)
                    {
                        ErrorCode = 1;     // неправильний індекс
                        return null;
                    }

                    ErrorCode = 0;
                    return books[index];
                }

                set
                {
                    if (index < 0 || index >= books.Length)
                    {
                        ErrorCode = 1;     // неправильний індекс
                        return;
                    }

                    if (value.Title.Length < 2)
                    {
                        ErrorCode = 2;     // назва занадто коротка
                        return;
                    }

                    books[index] = value;
                    ErrorCode = 0;
                }
            }

            public int Length => books.Length;
        }

        // ------------------ КНОПКА ПУСК -----------------------
        private void button1_Click(object sender, EventArgs e)
        {
            Library lib = new Library(5);

            string msg = "";

            Book b1 = new Book { Title = "Тіні забутих предків", Author = "М.Коцюбинський", Year = 1911 };
            Book b2 = new Book { Title = "Кайдашева сім'я", Author = "І.Нечуй-Левицький", Year = 1879 };
            Book b3 = new Book { Title = "М", Author = "Хтось", Year = 2020 };   // коротка назва → помилка
            Book b4 = new Book { Title = "Лісова пісня", Author = "Леся Українка", Year = 1911 };

            // 1
            lib[0] = b1;
            msg += lib.ErrorCode == 0 ? "1 Книга додана\n" : "1 ПОМИЛКА\n";

            // 2
            lib[1] = b2;
            msg += lib.ErrorCode == 0 ? "2 Книга додана\n" : "2 ПОМИЛКА\n";

            // 3 (помилка)
            lib[2] = b3;
            msg += lib.ErrorCode == 0 ? "3 Книга додана\n" : "3 ПОМИЛКА (надто коротка назва)\n";

            // 4
            lib[3] = b4;
            msg += lib.ErrorCode == 0 ? "4 Книга додана\n" : "4 ПОМИЛКА\n";

            label1.Text = msg;

            // Виводимо ті книги, що записані правильно
            string msg2 = "";

            for (int i = 0; i < lib.Length; i++)
            {
                if (lib[i] != null)
                    msg2 += lib[i].ToString() + "\n";
            }

            label2.Text = msg2;
        }
    }
}
