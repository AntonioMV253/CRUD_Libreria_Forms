using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CRUD_Libreria_Forms.Models;
using CRUD_Libreria_Forms.Services;

namespace CRUD_Libreria_Forms.Forms
{
    public partial class AdminUsuariosForm : Form
    {
        private readonly IUsersService _users;
        private readonly ILoansService _loans;
        private readonly IBooksService _books;

        private readonly BindingSource _bsUsers = new();
        private readonly BindingSource _bsLoans = new();
        private AdminLibros? _booksForm;

        public AdminUsuariosForm(IBooksService books, IUsersService users, ILoansService loans)
        {
            InitializeComponent();

            _books = books;
            _users = users;
            _loans = loans;

#if DEBUG
            var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            var usersPath = Path.Combine(projectRoot, "Data", "users.json");
            var loansPath = Path.Combine(projectRoot, "Data", "loans.json");
            Directory.CreateDirectory(Path.GetDirectoryName(usersPath)!);
            if (!File.Exists(usersPath)) File.WriteAllText(usersPath, "[]");
            if (!File.Exists(loansPath)) File.WriteAllText(loansPath, "[]");
#else
            var baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CRUD_Libreria_Forms");
            Directory.CreateDirectory(baseDir);
            var usersPath = Path.Combine(baseDir, "users.json");
            var loansPath = Path.Combine(baseDir, "loans.json");
            if (!File.Exists(usersPath)) File.WriteAllText(usersPath, "[]");
            if (!File.Exists(loansPath)) File.WriteAllText(loansPath, "[]");
#endif

            dataGridView1.AutoGenerateColumns = false;
            ID.DataPropertyName = nameof(User.ID);
            Nombre.DataPropertyName = nameof(User.Nombre);
            Correo.DataPropertyName = nameof(User.Correo);

            _bsUsers.DataSource = _users.Users;
            dataGridView1.DataSource = _bsUsers;

            comboBox1.DisplayMember = nameof(User.Nombre);
            comboBox1.ValueMember = nameof(User.ID);
            comboBox1.DataSource = _bsUsers;

            dataGridView2.AutoGenerateColumns = false;
            dataGridViewTextBoxColumn1.DataPropertyName = nameof(LoanView.ID);
            Libro.DataPropertyName = nameof(LoanView.Libro);
            FechaPrestamo.DataPropertyName = nameof(LoanView.FechaPrestamo);

            _bsLoans.DataSource = new List<LoanView>();
            dataGridView2.DataSource = _bsLoans;

            StyleGrid(dataGridView1);
            StyleGrid(dataGridView2);

            comboBox1.SelectedValueChanged += (s, e) => RefreshLoansGrid();
            _users.Changed += OnUsersChanged;
            _loans.Changed += OnLoansChanged;


            AddUserButton.Click += AddUser;
            UpdateUserButton.Click += EditUser;
            DeleteUserButton.Click += DeleteUser;

            button1.Click += AddLoan;
            button3.Click += DeleteLoan;

            RefreshLoansGrid();
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro;
        }

        private void OnUsersChanged(object? s, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)RefreshLoansGrid);
        }

        private void OnLoansChanged(object? s, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)RefreshLoansGrid);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _users.Changed -= OnUsersChanged;
            _loans.Changed -= OnLoansChanged;
            base.OnFormClosed(e);
        }

        private void AddUser(object? s, EventArgs e)
        {
            using var dlg = new UserPrompt();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
                _users.Add(dlg.Result);
        }

        private void EditUser(object? s, EventArgs e)
        {
            if (_bsUsers.Current is not User u)
            {
                MessageBox.Show("Selecciona un usuario.");
                return;
            }
            using var dlg = new UserPrompt(u);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
            {
                var edited = dlg.Result; edited.ID = u.ID;
                _users.Update(edited);
            }
        }

        private void DeleteUser(object? s, EventArgs e)
        {
            if (_bsUsers.Current is not User u)
            {
                MessageBox.Show("Selecciona un usuario.");
                return;
            }
            if (MessageBox.Show($"¿Eliminar a \"{u.Nombre}\"?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _users.Delete(u.ID);
            }
        }

        private void RefreshLoansGrid()
        {
            if (comboBox1.SelectedValue is int userId)
            {
                var loans = _loans.GetLoansByUser(userId);
                var join = loans
                    .Select(l => new LoanView
                    {
                        ID = l.ID,
                        Libro = _books.Books.FirstOrDefault(b => b.ID == l.BookID)?.Titulo ?? "(desconocido)",
                        FechaPrestamo = l.FechaPrestamo
                    })
                    .OrderByDescending(x => x.FechaPrestamo)
                    .ToList();

                _bsLoans.DataSource = join;
                dataGridView2.DataSource = _bsLoans;
            }
            else
            {
                _bsLoans.DataSource = new List<LoanView>();
                dataGridView2.DataSource = _bsLoans;
            }
        }

        private void AddLoan(object? s, EventArgs e)
        {
            if (comboBox1.SelectedValue is not int userId)
            {
                MessageBox.Show("Selecciona un usuario.");
                return;
            }
            if (_books.Books.Count == 0)
            {
                MessageBox.Show("No hay libros disponibles.");
                return;
            }

            using var dlg = new LoanPrompt(_books.Books.ToList());
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var loan = new Loan
                {
                    UserID = userId,
                    BookID = dlg.SelectedBookId,
                    FechaPrestamo = dlg.SelectedDate
                };
                _loans.Add(loan);

                var bk = _books.Books.FirstOrDefault(b => b.ID == loan.BookID);
                if (bk != null) { bk.VecesPrestado++; _books.Update(bk); }

                RefreshLoansGrid();
            }
        }

        private void DeleteLoan(object? s, EventArgs e)
        {
            if (dataGridView2.CurrentRow?.DataBoundItem is not LoanView lv)
            {
                MessageBox.Show("Selecciona un préstamo.");
                return;
            }
            var loan = _loans.GetById(lv.ID);
            if (loan == null) return;

            if (MessageBox.Show($"¿Eliminar préstamo de \"{lv.Libro}\"?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _loans.Delete(loan.ID);

                var bk = _books.Books.FirstOrDefault(b => b.ID == loan.BookID);
                if (bk != null && bk.VecesPrestado > 0) { bk.VecesPrestado--; _books.Update(bk); }

                RefreshLoansGrid();
            }
        }

        private sealed class UserPrompt : Form
        {
            private readonly TextBox _txtNombre = new();
            private readonly TextBox _txtCorreo = new();
            private readonly Button _ok = new() { Text = "Guardar" };
            private readonly Button _cancel = new() { Text = "Cancelar" };

            public User? Result { get; private set; }

            public UserPrompt(User? u = null)
            {
                Text = u == null ? "Añadir usuario" : "Editar usuario";
                StartPosition = FormStartPosition.CenterParent;
                Font = new Font("Segoe UI", 10f);
                ClientSize = new Size(420, 180);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false; MinimizeBox = false;

                var tlp = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 4,
                    Padding = new Padding(16)
                };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
                Controls.Add(tlp);

                tlp.Controls.Add(new Label { Text = "Nombre", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
                tlp.Controls.Add(_txtNombre, 1, 0);
                tlp.Controls.Add(new Label { Text = "Correo", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
                tlp.Controls.Add(_txtCorreo, 1, 1);

                var panelBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
                panelBtns.Controls.Add(_cancel);
                panelBtns.Controls.Add(_ok);
                tlp.Controls.Add(panelBtns, 0, 3);
                tlp.SetColumnSpan(panelBtns, 2);

                _ok.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(_txtNombre.Text))
                    {
                        MessageBox.Show("El nombre es obligatorio."); return;
                    }
                    Result = new User
                    {
                        Nombre = _txtNombre.Text.Trim(),
                        Correo = _txtCorreo.Text.Trim()
                    };
                    DialogResult = DialogResult.OK; Close();
                };
                _cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

                if (u != null)
                {
                    _txtNombre.Text = u.Nombre;
                    _txtCorreo.Text = u.Correo;
                }
            }
        }

        private sealed class LoanPrompt : Form
        {
            private readonly ComboBox _cbLibro = new() { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly DateTimePicker _dtp = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            private readonly Button _ok = new() { Text = "Registrar" };
            private readonly Button _cancel = new() { Text = "Cancelar" };

            public int SelectedBookId => ((Book)_cbLibro.SelectedItem).ID;
            public DateTime SelectedDate => _dtp.Value.Date;

            public LoanPrompt(IList<Book> books)
            {
                Text = "Registrar préstamo";
                StartPosition = FormStartPosition.CenterParent;
                Font = new Font("Segoe UI", 10f);
                ClientSize = new Size(420, 180);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false; MinimizeBox = false;

                var tlp = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 4,
                    Padding = new Padding(16)
                };
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
                tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
                tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
                Controls.Add(tlp);

                tlp.Controls.Add(new Label { Text = "Libro", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
                tlp.Controls.Add(_cbLibro, 1, 0);
                tlp.Controls.Add(new Label { Text = "Fecha", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
                tlp.Controls.Add(_dtp, 1, 1);

                var panelBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
                panelBtns.Controls.Add(_cancel);
                panelBtns.Controls.Add(_ok);
                tlp.Controls.Add(panelBtns, 0, 3);
                tlp.SetColumnSpan(panelBtns, 2);

                _cbLibro.DataSource = books.ToList();
                _cbLibro.DisplayMember = nameof(Book.Titulo);
                _cbLibro.ValueMember = nameof(Book.ID);

                _ok.Click += (s, e) =>
                {
                    if (_cbLibro.SelectedItem == null)
                    {
                        MessageBox.Show("Selecciona un libro."); return;
                    }
                    DialogResult = DialogResult.OK; Close();
                };
                _cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            }
        }

        private void BookAdminOpenButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
