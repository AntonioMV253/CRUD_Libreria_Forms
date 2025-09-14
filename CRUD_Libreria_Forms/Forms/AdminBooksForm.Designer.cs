namespace CRUD_Libreria_Forms
{
    partial class AdminLibros
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            GestionLabel = new Label();
            AdminLibrosGroupBox = new GroupBox();
            LibrosDataGrid = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TituloLibro = new DataGridViewTextBoxColumn();
            AutorLibro = new DataGridViewTextBoxColumn();
            AñoLibro = new DataGridViewTextBoxColumn();
            AddBookButton = new Button();
            UpdateBookButton = new Button();
            DeleteBookButton = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ChartsBookGroupBox = new GroupBox();
            BooksGivenChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1 = new GroupBox();
            UsersActivityChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            AdminUsersOpen = new Button();
            label1 = new Label();
            AdminLibrosGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LibrosDataGrid).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ChartsBookGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)BooksGivenChart).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)UsersActivityChart).BeginInit();
            SuspendLayout();
            // 
            // GestionLabel
            // 
            GestionLabel.AutoSize = true;
            GestionLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            GestionLabel.Location = new Point(12, 9);
            GestionLabel.Name = "GestionLabel";
            GestionLabel.Size = new Size(395, 45);
            GestionLabel.TabIndex = 0;
            GestionLabel.Text = "GESTION DE BIBLIOTECA";
            // 
            // AdminLibrosGroupBox
            // 
            AdminLibrosGroupBox.Controls.Add(LibrosDataGrid);
            AdminLibrosGroupBox.Location = new Point(12, 151);
            AdminLibrosGroupBox.Name = "AdminLibrosGroupBox";
            AdminLibrosGroupBox.Size = new Size(441, 196);
            AdminLibrosGroupBox.TabIndex = 1;
            AdminLibrosGroupBox.TabStop = false;
            AdminLibrosGroupBox.Text = "Administrar libros";
            // 
            // LibrosDataGrid
            // 
            LibrosDataGrid.AllowUserToAddRows = false;
            LibrosDataGrid.AllowUserToDeleteRows = false;
            LibrosDataGrid.BorderStyle = BorderStyle.None;
            LibrosDataGrid.CausesValidation = false;
            LibrosDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            LibrosDataGrid.Columns.AddRange(new DataGridViewColumn[] { ID, TituloLibro, AutorLibro, AñoLibro });
            LibrosDataGrid.Location = new Point(0, 22);
            LibrosDataGrid.MultiSelect = false;
            LibrosDataGrid.Name = "LibrosDataGrid";
            LibrosDataGrid.ReadOnly = true;
            LibrosDataGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            LibrosDataGrid.Size = new Size(441, 174);
            LibrosDataGrid.TabIndex = 0;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // TituloLibro
            // 
            TituloLibro.HeaderText = "Titulo";
            TituloLibro.Name = "TituloLibro";
            TituloLibro.ReadOnly = true;
            // 
            // AutorLibro
            // 
            AutorLibro.HeaderText = "Autor";
            AutorLibro.Name = "AutorLibro";
            AutorLibro.ReadOnly = true;
            // 
            // AñoLibro
            // 
            AñoLibro.HeaderText = "Año";
            AñoLibro.Name = "AñoLibro";
            AñoLibro.ReadOnly = true;
            // 
            // AddBookButton
            // 
            AddBookButton.BackColor = SystemColors.Highlight;
            AddBookButton.FlatStyle = FlatStyle.Flat;
            AddBookButton.ForeColor = SystemColors.Control;
            AddBookButton.Location = new Point(3, 3);
            AddBookButton.Name = "AddBookButton";
            AddBookButton.Size = new Size(131, 31);
            AddBookButton.TabIndex = 2;
            AddBookButton.Text = "Añadir";
            AddBookButton.UseVisualStyleBackColor = false;
            // 
            // UpdateBookButton
            // 
            UpdateBookButton.BackColor = SystemColors.Highlight;
            UpdateBookButton.FlatStyle = FlatStyle.Flat;
            UpdateBookButton.ForeColor = SystemColors.Control;
            UpdateBookButton.Location = new Point(140, 3);
            UpdateBookButton.Name = "UpdateBookButton";
            UpdateBookButton.Size = new Size(139, 31);
            UpdateBookButton.TabIndex = 3;
            UpdateBookButton.Text = "Editar";
            UpdateBookButton.UseVisualStyleBackColor = false;
            // 
            // DeleteBookButton
            // 
            DeleteBookButton.BackColor = Color.IndianRed;
            DeleteBookButton.FlatStyle = FlatStyle.Flat;
            DeleteBookButton.ForeColor = SystemColors.Control;
            DeleteBookButton.Location = new Point(285, 3);
            DeleteBookButton.Name = "DeleteBookButton";
            DeleteBookButton.Size = new Size(133, 31);
            DeleteBookButton.TabIndex = 4;
            DeleteBookButton.Text = "Eliminar";
            DeleteBookButton.UseVisualStyleBackColor = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(AddBookButton);
            flowLayoutPanel1.Controls.Add(UpdateBookButton);
            flowLayoutPanel1.Controls.Add(DeleteBookButton);
            flowLayoutPanel1.Location = new Point(12, 350);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(423, 36);
            flowLayoutPanel1.TabIndex = 5;
            // 
            // ChartsBookGroupBox
            // 
            ChartsBookGroupBox.Controls.Add(BooksGivenChart);
            ChartsBookGroupBox.Location = new Point(548, 23);
            ChartsBookGroupBox.Name = "ChartsBookGroupBox";
            ChartsBookGroupBox.Size = new Size(398, 188);
            ChartsBookGroupBox.TabIndex = 6;
            ChartsBookGroupBox.TabStop = false;
            ChartsBookGroupBox.Text = "Libros más prestados";
            // 
            // BooksGivenChart
            // 
            chartArea3.Name = "ChartArea1";
            BooksGivenChart.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            BooksGivenChart.Legends.Add(legend3);
            BooksGivenChart.Location = new Point(0, 22);
            BooksGivenChart.Name = "BooksGivenChart";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            BooksGivenChart.Series.Add(series3);
            BooksGivenChart.Size = new Size(398, 166);
            BooksGivenChart.TabIndex = 0;
            BooksGivenChart.Text = "chart2";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(UsersActivityChart);
            groupBox1.Location = new Point(548, 230);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(398, 188);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Usuarios con más actividad";
            // 
            // UsersActivityChart
            // 
            chartArea4.Name = "ChartArea1";
            UsersActivityChart.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            UsersActivityChart.Legends.Add(legend4);
            UsersActivityChart.Location = new Point(0, 22);
            UsersActivityChart.Name = "UsersActivityChart";
            UsersActivityChart.RightToLeft = RightToLeft.No;
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            UsersActivityChart.Series.Add(series4);
            UsersActivityChart.Size = new Size(398, 166);
            UsersActivityChart.TabIndex = 0;
            UsersActivityChart.Text = "chart1";
            // 
            // AdminUsersOpen
            // 
            AdminUsersOpen.BackColor = SystemColors.Highlight;
            AdminUsersOpen.FlatStyle = FlatStyle.Flat;
            AdminUsersOpen.ForeColor = SystemColors.Control;
            AdminUsersOpen.Location = new Point(548, 439);
            AdminUsersOpen.Name = "AdminUsersOpen";
            AdminUsersOpen.Size = new Size(398, 31);
            AdminUsersOpen.TabIndex = 5;
            AdminUsersOpen.Text = "Administrar usuarios";
            AdminUsersOpen.UseVisualStyleBackColor = false;
            AdminUsersOpen.Click += AdminUsersOpen_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 67);
            label1.Name = "label1";
            label1.Size = new Size(527, 45);
            label1.TabIndex = 8;
            label1.Text = "La Aplicación de Gestión de Biblioteca es una herramienta diseñada para facilitar la administración de libros, usuarios y préstamos dentro de una biblioteca.";
            label1.Click += this.label1_Click;
            // 
            // AdminLibros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(988, 563);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(ChartsBookGroupBox);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(AdminUsersOpen);
            Controls.Add(AdminLibrosGroupBox);
            Controls.Add(GestionLabel);
            Name = "AdminLibros";
            Text = "Administrar Libros";
            AdminLibrosGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)LibrosDataGrid).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ChartsBookGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)BooksGivenChart).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)UsersActivityChart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label GestionLabel;
        private GroupBox AdminLibrosGroupBox;
        private DataGridView LibrosDataGrid;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TituloLibro;
        private DataGridViewTextBoxColumn AutorLibro;
        private DataGridViewTextBoxColumn AñoLibro;
        private Button AddBookButton;
        private Button UpdateBookButton;
        private Button DeleteBookButton;
        private FlowLayoutPanel flowLayoutPanel1;
        private GroupBox ChartsBookGroupBox;
        private System.Windows.Forms.DataVisualization.Charting.Chart BooksGivenChart;
        private GroupBox groupBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart UsersActivityChart;
        private Button AdminUsersOpen;
        private Label label1;
    }
}
