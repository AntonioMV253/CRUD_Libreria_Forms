namespace CRUD_Libreria_Forms.Forms
{
    partial class AdminUsuariosForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UsersGroupBox = new GroupBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Correo = new DataGridViewTextBoxColumn();
            flowLayoutPanel1 = new FlowLayoutPanel();
            AddUserButton = new Button();
            UpdateUserButton = new Button();
            DeleteUserButton = new Button();
            groupBox1 = new GroupBox();
            dataGridView2 = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            Libro = new DataGridViewTextBoxColumn();
            FechaPrestamo = new DataGridViewTextBoxColumn();
            comboBox1 = new ComboBox();
            flowLayoutPanel2 = new FlowLayoutPanel();
            button1 = new Button();
            button3 = new Button();
            BookAdminOpenButton = new Button();
            UsersGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // UsersGroupBox
            // 
            UsersGroupBox.Controls.Add(dataGridView1);
            UsersGroupBox.Controls.Add(flowLayoutPanel1);
            UsersGroupBox.Location = new Point(24, 21);
            UsersGroupBox.Name = "UsersGroupBox";
            UsersGroupBox.Size = new Size(706, 205);
            UsersGroupBox.TabIndex = 0;
            UsersGroupBox.TabStop = false;
            UsersGroupBox.Text = "Usuarios";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Nombre, Correo });
            dataGridView1.Location = new Point(9, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.Size = new Size(650, 119);
            dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Correo
            // 
            Correo.HeaderText = "Correo";
            Correo.Name = "Correo";
            Correo.ReadOnly = true;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(AddUserButton);
            flowLayoutPanel1.Controls.Add(UpdateUserButton);
            flowLayoutPanel1.Controls.Add(DeleteUserButton);
            flowLayoutPanel1.Location = new Point(12, 147);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(356, 36);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // AddUserButton
            // 
            AddUserButton.BackColor = SystemColors.Highlight;
            AddUserButton.FlatStyle = FlatStyle.Flat;
            AddUserButton.ForeColor = SystemColors.Control;
            AddUserButton.Location = new Point(3, 3);
            AddUserButton.Name = "AddUserButton";
            AddUserButton.Size = new Size(109, 31);
            AddUserButton.TabIndex = 2;
            AddUserButton.Text = "Añadir";
            AddUserButton.UseVisualStyleBackColor = false;
            // 
            // UpdateUserButton
            // 
            UpdateUserButton.BackColor = SystemColors.Highlight;
            UpdateUserButton.FlatStyle = FlatStyle.Flat;
            UpdateUserButton.ForeColor = SystemColors.Control;
            UpdateUserButton.Location = new Point(118, 3);
            UpdateUserButton.Name = "UpdateUserButton";
            UpdateUserButton.Size = new Size(119, 31);
            UpdateUserButton.TabIndex = 3;
            UpdateUserButton.Text = "Editar";
            UpdateUserButton.UseVisualStyleBackColor = false;
            // 
            // DeleteUserButton
            // 
            DeleteUserButton.BackColor = Color.IndianRed;
            DeleteUserButton.FlatStyle = FlatStyle.Flat;
            DeleteUserButton.ForeColor = SystemColors.Control;
            DeleteUserButton.Location = new Point(243, 3);
            DeleteUserButton.Name = "DeleteUserButton";
            DeleteUserButton.Size = new Size(102, 31);
            DeleteUserButton.TabIndex = 4;
            DeleteUserButton.Text = "Eliminar";
            DeleteUserButton.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(BookAdminOpenButton);
            groupBox1.Controls.Add(flowLayoutPanel2);
            groupBox1.Location = new Point(24, 244);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(743, 194);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Libros prestados a Clientes";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, Libro, FechaPrestamo });
            dataGridView2.Location = new Point(17, 51);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.ScrollBars = ScrollBars.None;
            dataGridView2.Size = new Size(425, 119);
            dataGridView2.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // Libro
            // 
            Libro.HeaderText = "Libro";
            Libro.Name = "Libro";
            Libro.ReadOnly = true;
            // 
            // FechaPrestamo
            // 
            FechaPrestamo.HeaderText = "Fecha prestamo";
            FechaPrestamo.Name = "FechaPrestamo";
            FechaPrestamo.ReadOnly = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(17, 22);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(425, 23);
            comboBox1.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(button1);
            flowLayoutPanel2.Controls.Add(button3);
            flowLayoutPanel2.Location = new Point(475, 22);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(196, 81);
            flowLayoutPanel2.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(181, 31);
            button1.TabIndex = 2;
            button1.Text = "Añadir";
            button1.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.IndianRed;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = SystemColors.Control;
            button3.Location = new Point(3, 40);
            button3.Name = "button3";
            button3.Size = new Size(181, 31);
            button3.TabIndex = 4;
            button3.Text = "Eliminar";
            button3.UseVisualStyleBackColor = false;
            // 
            // BookAdminOpenButton
            // 
            BookAdminOpenButton.BackColor = SystemColors.Highlight;
            BookAdminOpenButton.FlatStyle = FlatStyle.Flat;
            BookAdminOpenButton.ForeColor = SystemColors.Control;
            BookAdminOpenButton.Location = new Point(478, 125);
            BookAdminOpenButton.Name = "BookAdminOpenButton";
            BookAdminOpenButton.Size = new Size(181, 31);
            BookAdminOpenButton.TabIndex = 5;
            BookAdminOpenButton.Text = "Regresar a Biblioteca";
            BookAdminOpenButton.UseVisualStyleBackColor = false;
            BookAdminOpenButton.Click += BookAdminOpenButton_Click;
            // 
            // AdminUsuariosForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(UsersGroupBox);
            Name = "AdminUsuariosForm";
            Text = "AdminUsuariosForm";
            UsersGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox UsersGroupBox;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Correo;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button AddUserButton;
        private Button UpdateUserButton;
        private Button DeleteUserButton;
        private GroupBox groupBox1;
        private ComboBox comboBox1;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button button1;
        private Button button3;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn Libro;
        private DataGridViewTextBoxColumn FechaPrestamo;
        private Button BookAdminOpenButton;
    }
}