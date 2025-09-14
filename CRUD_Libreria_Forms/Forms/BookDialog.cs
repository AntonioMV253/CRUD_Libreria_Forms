using CRUD_Libreria_Forms.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_Libreria_Forms.Forms
{
    public partial class BookDialog : Form
    {
        private TextBox txtTitulo = new();
        private TextBox txtAutor = new();
        private NumericUpDown nudAnio = new() { Minimum = 0, Maximum = 3000, Value = 2000 };
        private Button btnOk = new() { Text = "Guardar" };
        private Button btnCancel = new() { Text = "Cancelar" };

        public Book? Result { get; private set; }

        public BookDialog(Book? book = null)
        {
            Text = book == null ? "Añadir libro" : "Editar libro";
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            ClientSize = new Size(420, 220);

            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(16)
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 3; i++) tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            Controls.Add(tlp);

            tlp.Controls.Add(new Label { Text = "Título", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            tlp.Controls.Add(txtTitulo, 1, 0);
            tlp.Controls.Add(new Label { Text = "Autor", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            tlp.Controls.Add(txtAutor, 1, 1);
            tlp.Controls.Add(new Label { Text = "Año", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            tlp.Controls.Add(nudAnio, 1, 2);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnOk);
            tlp.Controls.Add(buttons, 0, 4);
            tlp.SetColumnSpan(buttons, 2);

            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text)) { MessageBox.Show("El título es obligatorio."); return; }
                if (string.IsNullOrWhiteSpace(txtAutor.Text)) { MessageBox.Show("El autor es obligatorio."); return; }

                Result = new Book
                {
                    ID = book?.ID ?? 0,
                    Titulo = txtTitulo.Text.Trim(),
                    Autor = txtAutor.Text.Trim(),
                    Anio = (int)nudAnio.Value
                };
                DialogResult = DialogResult.OK;
                Close();
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            if (book != null)
            {
                txtTitulo.Text = book.Titulo;
                txtAutor.Text = book.Autor;
                nudAnio.Value = book.Anio;
            }
        }
    }
}
