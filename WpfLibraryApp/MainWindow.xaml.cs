using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfLibraryApp
{
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }

        public Account(string login, string password)
        {
            Login = login;
            Password = password;
        }
    }

    public class Department
    {
        public string Name { get; set; }

        public Department(string name)
        {
            Name = name;
        }
    }

    public abstract class User
    {
        public string FullName { get; set; }
        public Account Account { get; set; }

        protected User(string fullName, Account account)
        {
            FullName = fullName;
            Account = account;
        }
    }

    public class Client : User
    {
        public string LibraryCardNumber { get; set; }

        public Client(string fullName, Account account, string cardNumber)
            : base(fullName, account)
        {
            LibraryCardNumber = cardNumber;
        }
    }

    public class Employee : User
    {
        public Department Department { get; set; }
        public string Position { get; set; }

        public Employee(string fullName, Account account, Department department, string position)
            : base(fullName, account)
        {
            Department = department;
            Position = position;
        }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }

        public override string ToString()
        {
            return $"«{Title}» — {Author} ({Year} г.)";
        }
    }

    public partial class MainWindow : Window
    {
        private List<User> _users;
        private List<Book> _books;

        public MainWindow()
        {
            InitializeComponent();

            _books = new List<Book>
            {
                new Book { Id = 1, Title = "Преступление и наказание", Author = "Ф. М. Достоевский", Year = 1866, IsAvailable = true },
                new Book { Id = 2, Title = "Мастер и Маргарита", Author = "М. А. Булгаков", Year = 1967, IsAvailable = false },
                new Book { Id = 3, Title = "Война и мир", Author = "Л. Н. Толстой", Year = 1869, IsAvailable = true }
            };

            var dept = new Department("Абонементный отдел");
            _users = new List<User>
            {
                new Client("Иванов Иван", new Account("client", "123"), "ЧБ-001"),
                new Employee("Петрова Анна", new Account("admin", "123"), dept, "Библиотекарь")
            };
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            User currentUser = _users.FirstOrDefault(u => u.Account.Login == LoginTextBox.Text && u.Account.Password == PasswordBox.Password);

            if (currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль!");
                return;
            }

            LoginPanel.Visibility = Visibility.Collapsed;

            if (currentUser is Client client)
            {
                ClientInfoText.Text = $"Клиент: {client.FullName} (Билет № {client.LibraryCardNumber})";
                BooksListBox.ItemsSource = _books;
                ClientPanel.Visibility = Visibility.Visible;
            }
            else if (currentUser is Employee employee)
            {
                EmployeeInfoText.Text = $"Сотрудник: {employee.FullName} | Отдел: {employee.Department.Name}";
                BooksDataGrid.ItemsSource = _books;
                EmployeePanel.Visibility = Visibility.Visible;
            }
        }
    }
}