using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CRUD_Libreria_Forms.Models;
using CRUD_Libreria_Forms.Services;

namespace CRUD_Libreria_Forms.Forms
{
    public partial class LoanDialog : Form
    {
        private ComboBox cbLibro = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private DateTimePicker dtpFecha = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        private Button btnOk = new() { Text = "Registrar" };
        private Button btnCancel = new() { Text = "Cancelar" };

        public int SelectedBookId => ((Book)cbLibro.SelectedItem).ID;
        public DateTime SelectedDate => dtpFecha.Value.Date;

        public LoanDialog(IBooksService booksService)
        {
            Text = "Registrar préstamo";
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(420, 180);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(16) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            Controls.Add(tlp);

            tlp.Controls.Add(new Label { Text = "Libro", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            tlp.Controls.Add(cbLibro, 1, 0);
            tlp.Controls.Add(new Label { Text = "Fecha", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            tlp.Controls.Add(dtpFecha, 1, 1);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnOk);
            tlp.Controls.Add(buttons, 0, 3);
            tlp.SetColumnSpan(buttons, 2);

            cbLibro.DataSource = booksService.Books.ToList(); 
            cbLibro.DisplayMember = nameof(Book.Titulo);
            cbLibro.ValueMember = nameof(Book.ID);

            btnOk.Click += (s, e) =>
            {
                if (cbLibro.SelectedItem == null) { MessageBox.Show("Selecciona un libro."); return; }
                DialogResult = DialogResult.OK; Close();
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }
    }
}
