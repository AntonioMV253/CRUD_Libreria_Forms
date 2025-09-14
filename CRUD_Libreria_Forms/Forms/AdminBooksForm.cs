using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CRUD_Libreria_Forms.Forms;
using CRUD_Libreria_Forms.Models;
using CRUD_Libreria_Forms.Services;
using System.IO;
using Microsoft.VisualBasic.ApplicationServices;

namespace CRUD_Libreria_Forms
{
    public partial class AdminLibros : Form
    {
        private readonly IBooksService _books;
        string path;
        private AdminUsuariosForm? _usersForm;
        private readonly IUsersService _users;  
        private readonly ILoansService _loans;
        public AdminLibros()
        {
            InitializeComponent();

            var baseDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CRUD_Libreria_Forms");

            var booksPath = Path.Combine(baseDir, "books.json");
            var usersPath = Path.Combine(baseDir, "users.json");
            var loansPath = Path.Combine(baseDir, "loans.json");

            Directory.CreateDirectory(baseDir);
            if (!File.Exists(usersPath)) File.WriteAllText(usersPath, "[]");
            if (!File.Exists(loansPath)) File.WriteAllText(loansPath, "[]");

            _books = new BooksService(booksPath);
            _users = new UsersService(usersPath);
            _loans = new LoansService(loansPath);   

            LibrosDataGrid.AutoGenerateColumns = false;
            ID.DataPropertyName = nameof(Book.ID);
            TituloLibro.DataPropertyName = nameof(Book.Titulo);
            AutorLibro.DataPropertyName = nameof(Book.Autor);
            AñoLibro.DataPropertyName = nameof(Book.Anio);
            LibrosDataGrid.DataSource = _books.Books;

            LibrosDataGrid.AllowUserToAddRows = false;
            LibrosDataGrid.AllowUserToDeleteRows = false;
            LibrosDataGrid.ReadOnly = true;
            LibrosDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            LibrosDataGrid.RowHeadersVisible = false;
            LibrosDataGrid.EnableHeadersVisualStyles = false;
            LibrosDataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro;

            SetupChart(BooksGivenChart);
            SetupChart(UsersActivityChart);
            RefreshCharts();

            _books.Changed += (_, __) => RefreshCharts();
            _users.Changed += (_, __) => RefreshCharts(); 
            _loans.Changed += (_, __) => RefreshCharts(); 

            AddBookButton.Click += AddBook;
            UpdateBookButton.Click += EditBook;
            DeleteBookButton.Click += DeleteBook;
        }


        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Si tiene Owner (el AdminLibros) y no está destruido
            if (this.Owner != null && !this.Owner.IsDisposed)
                this.Owner.Show();   // vuelve a mostrar la ventana padre

            // Si te suscribiste a eventos (Changed, etc.), aquí puedes desuscribirlos
            // _users.Changed -= ...;
            // _loans.Changed -= ...;

            base.OnFormClosed(e);
        }




        private static void SetupChart(Chart c)
        {
            c.Series.Clear(); c.ChartAreas.Clear(); c.Legends.Clear();

            var area = new ChartArea("area");
            area.AxisX.Interval = 1;             
            area.AxisX.LabelStyle.Angle = -25;     
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.Minimum = 0;                
            c.ChartAreas.Add(area);

            var s = new Series("data")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "0",
                IsXValueIndexed = true             
            };
            s["PointWidth"] = "0.6";   
            c.Series.Add(s);
        }



        private void RefreshCharts()
        {
            var bookCounts = _loans.Loans
                .GroupBy(l => l.BookID)
                .ToDictionary(g => g.Key, g => g.Count());

            var topBooks = _books.Books
                .Select(b => (
                    Nombre: b.Titulo,
                    Valor: bookCounts.TryGetValue(b.ID, out var c) ? c : 0
                ))
                .OrderByDescending(x => x.Valor)
                .ThenBy(x => x.Nombre)
                .Take(5)
                .ToList();

            SetChart(BooksGivenChart, topBooks);

            var userCounts = _loans.Loans
                .GroupBy(l => l.UserID)
                .ToDictionary(g => g.Key, g => g.Count());

            var topUsers = _users.Users
                .Select(u => (
                    Nombre: u.Nombre,
                    Valor: userCounts.TryGetValue(u.ID, out var c) ? c : 0
                ))
                .OrderByDescending(x => x.Valor)
                .ThenBy(x => x.Nombre)
                .Take(5)
                .ToList();

            SetChart(UsersActivityChart, topUsers);
        }



        private static void SetChart(Chart chart, IReadOnlyList<(string Nombre, int Valor)> data)
        {
            var s = chart.Series["data"]; s.Points.Clear();
            foreach (var x in data.OrderBy(d => d.Valor))
                s.Points.AddXY(x.Nombre, x.Valor);
        }

        private void AddBook(object? s, EventArgs e)
        {
            using var dlg = new BookDialog();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
            {
                _books.Add(dlg.Result);
            }
        }

        private void EditBook(object? s, EventArgs e)
        {
            if (LibrosDataGrid.CurrentRow?.DataBoundItem is not Book b)
            {
                MessageBox.Show("Selecciona un libro.");
                return;
            }
            using var dlg = new BookDialog(b);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
            {
                var edited = dlg.Result; edited.ID = b.ID;
                _books.Update(edited);
            }
        }

        private void DeleteBook(object? s, EventArgs e)
        {
            if (LibrosDataGrid.CurrentRow?.DataBoundItem is not Book b)
            {
                MessageBox.Show("Selecciona un libro.");
                return;
            }
            if (MessageBox.Show($"¿Eliminar \"{b.Titulo}\"?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _books.Delete(b.ID);
            }
        }


        private void AdminUsersOpen_Click(object? sender, EventArgs e)
        {
            var child = new AdminUsuariosForm(_books, _users, _loans);

            child.FormClosed += (_, __) =>
            {
                this.Show();
                this.Activate();
            };

            this.Hide();
            child.Show(this); 
        }


    }
}
