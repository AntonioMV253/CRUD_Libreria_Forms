using System;
using System.Drawing;
using System.Windows.Forms;
using CRUD_Libreria_Forms.Models;

namespace CRUD_Libreria_Forms.Forms
{
    public partial class UserDialog : Form
    {
        private TextBox txtNombre = new();
        private TextBox txtCorreo = new();
        private Button btnOk = new() { Text = "Guardar" };
        private Button btnCancel = new() { Text = "Cancelar" };

        public User? Result { get; private set; }

        public UserDialog(User? user = null)
        {
            Text = user == null ? "Añadir usuario" : "Editar usuario";
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            ClientSize = new Size(420, 200);

            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, Padding = new Padding(16) };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            Controls.Add(tlp);

            tlp.Controls.Add(new Label { Text = "Nombre", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            tlp.Controls.Add(txtNombre, 1, 0);
            tlp.Controls.Add(new Label { Text = "Correo", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            tlp.Controls.Add(txtCorreo, 1, 1);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnOk);
            tlp.Controls.Add(buttons, 0, 3);
            tlp.SetColumnSpan(buttons, 2);

            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es obligatorio."); return;
                }
                Result = new User
                {
                    Nombre = txtNombre.Text.Trim(),
                    Correo = txtCorreo.Text.Trim()
                };
                DialogResult = DialogResult.OK; Close();
            };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            if (user != null)
            {
                Result = user;
                txtNombre.Text = user.Nombre;
                txtCorreo.Text = user.Correo;
            }
        }
    }
}
