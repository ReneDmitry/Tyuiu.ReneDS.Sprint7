namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    partial class FormMain_RDS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_RDS));
            menuStripLibrary_RDS = new MenuStrip();
            ToolStripMenuItem_RDS = new ToolStripMenuItem();
            menuItemOpenFile_RDS = new ToolStripMenuItem();
            menuItemSaveFile_RDS = new ToolStripMenuItem();
            menuItemSaveAs_RDS = new ToolStripMenuItem();
            menuItemExit = new ToolStripMenuItem();
            menuItemEdit_RDS = new ToolStripMenuItem();
            menuItemAdd_RDS = new ToolStripMenuItem();
            menuItemEditRecord_RDS = new ToolStripMenuItem();
            menuItemDelete_RDS = new ToolStripMenuItem();
            menuItemStatistics_RDS = new ToolStripMenuItem();
            menuItemShowStatistics_RDS = new ToolStripMenuItem();
            menuItemShowChart_RDS = new ToolStripMenuItem();
            menuItemHelp_RDS = new ToolStripMenuItem();
            menuItemGuide_RDS = new ToolStripMenuItem();
            menuItemAbout_RDS = new ToolStripMenuItem();
            toolStripLibrary_RDS = new ToolStrip();
            toolStripButtonOpen_RDS = new ToolStripButton();
            toolStripButtonSave_RDS = new ToolStripButton();
            toolStripButtonAdd_RDS = new ToolStripButton();
            toolStripButtonEdit_RDS = new ToolStripButton();
            toolStripButtonDelete_RDS = new ToolStripButton();
            tabControlLibrary_RDS = new TabControl();
            tabPageBooks_RDS = new TabPage();
            tabPageReaders_RDS = new TabPage();
            tabPageLoans_RDS = new TabPage();
            panelBooksSearch_RDS = new Panel();
            labelBooksSearch_RDS = new Label();
            textBoxBooksSearch_RDS = new TextBox();
            labelBooksFilter_RDS = new Label();
            comboBoxBooksFilter_RDS = new ComboBox();
            buttonResetBooks_RDS = new Button();
            dataGridViewBooks_RDS = new DataGridView();
            panelReadersSearch_RDS = new Panel();
            labelReadersSearch_RDS = new Label();
            textBoxReadersSearch_RDS = new TextBox();
            buttonResetReaders_RDS = new Button();
            dataGridViewReaders_RDS = new DataGridView();
            panelLoans_RDS = new Panel();
            buttonIssueBook_RDS = new Button();
            buttonReturnBook_RDS = new Button();
            labelLoansFilter_RDS = new Label();
            comboBoxLoansFilter_RDS = new ComboBox();
            dataGridViewLoans_RDS = new DataGridView();
            menuStripLibrary_RDS.SuspendLayout();
            toolStripLibrary_RDS.SuspendLayout();
            tabControlLibrary_RDS.SuspendLayout();
            tabPageBooks_RDS.SuspendLayout();
            tabPageReaders_RDS.SuspendLayout();
            tabPageLoans_RDS.SuspendLayout();
            panelBooksSearch_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_RDS).BeginInit();
            panelReadersSearch_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReaders_RDS).BeginInit();
            panelLoans_RDS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLoans_RDS).BeginInit();
            SuspendLayout();
            // 
            // menuStripLibrary_RDS
            // 
            menuStripLibrary_RDS.BackColor = Color.White;
            menuStripLibrary_RDS.Font = new Font("Segoe UI", 11F);
            menuStripLibrary_RDS.ImageScalingSize = new Size(24, 24);
            menuStripLibrary_RDS.Items.AddRange(new ToolStripItem[] { ToolStripMenuItem_RDS, menuItemEdit_RDS, menuItemStatistics_RDS, menuItemHelp_RDS });
            menuStripLibrary_RDS.Location = new Point(0, 0);
            menuStripLibrary_RDS.Name = "menuStripLibrary_RDS";
            menuStripLibrary_RDS.Size = new Size(1406, 38);
            menuStripLibrary_RDS.TabIndex = 0;
            menuStripLibrary_RDS.Text = "menuStrip1";
            // 
            // ToolStripMenuItem_RDS
            // 
            ToolStripMenuItem_RDS.DropDownItems.AddRange(new ToolStripItem[] { menuItemOpenFile_RDS, menuItemSaveFile_RDS, menuItemSaveAs_RDS, menuItemExit });
            ToolStripMenuItem_RDS.Name = "ToolStripMenuItem_RDS";
            ToolStripMenuItem_RDS.Size = new Size(81, 34);
            ToolStripMenuItem_RDS.Text = "Файл";
            // 
            // menuItemOpenFile_RDS
            // 
            menuItemOpenFile_RDS.Name = "menuItemOpenFile_RDS";
            menuItemOpenFile_RDS.Size = new Size(268, 38);
            menuItemOpenFile_RDS.Text = "Открыть";
            // 
            // menuItemSaveFile_RDS
            // 
            menuItemSaveFile_RDS.Name = "menuItemSaveFile_RDS";
            menuItemSaveFile_RDS.Size = new Size(268, 38);
            menuItemSaveFile_RDS.Text = "Сохранить";
            // 
            // menuItemSaveAs_RDS
            // 
            menuItemSaveAs_RDS.Name = "menuItemSaveAs_RDS";
            menuItemSaveAs_RDS.Size = new Size(268, 38);
            menuItemSaveAs_RDS.Text = "Сохранить как ";
            // 
            // menuItemExit
            // 
            menuItemExit.Name = "menuItemExit";
            menuItemExit.Size = new Size(268, 38);
            menuItemExit.Text = "Выход";
            // 
            // menuItemEdit_RDS
            // 
            menuItemEdit_RDS.DropDownItems.AddRange(new ToolStripItem[] { menuItemAdd_RDS, menuItemEditRecord_RDS, menuItemDelete_RDS });
            menuItemEdit_RDS.Name = "menuItemEdit_RDS";
            menuItemEdit_RDS.Size = new Size(103, 34);
            menuItemEdit_RDS.Text = "Правка";
            // 
            // menuItemAdd_RDS
            // 
            menuItemAdd_RDS.Name = "menuItemAdd_RDS";
            menuItemAdd_RDS.Size = new Size(265, 38);
            menuItemAdd_RDS.Text = "Добавить";
            // 
            // menuItemEditRecord_RDS
            // 
            menuItemEditRecord_RDS.Name = "menuItemEditRecord_RDS";
            menuItemEditRecord_RDS.Size = new Size(265, 38);
            menuItemEditRecord_RDS.Text = "Редактировать";
            // 
            // menuItemDelete_RDS
            // 
            menuItemDelete_RDS.Name = "menuItemDelete_RDS";
            menuItemDelete_RDS.Size = new Size(265, 38);
            menuItemDelete_RDS.Text = "Удалить";
            // 
            // menuItemStatistics_RDS
            // 
            menuItemStatistics_RDS.DropDownItems.AddRange(new ToolStripItem[] { menuItemShowStatistics_RDS, menuItemShowChart_RDS });
            menuItemStatistics_RDS.Name = "menuItemStatistics_RDS";
            menuItemStatistics_RDS.Size = new Size(145, 34);
            menuItemStatistics_RDS.Text = "Статистика ";
            // 
            // menuItemShowStatistics_RDS
            // 
            menuItemShowStatistics_RDS.Name = "menuItemShowStatistics_RDS";
            menuItemShowStatistics_RDS.Size = new Size(326, 38);
            menuItemShowStatistics_RDS.Text = "Показать статистику ";
            // 
            // menuItemShowChart_RDS
            // 
            menuItemShowChart_RDS.Name = "menuItemShowChart_RDS";
            menuItemShowChart_RDS.Size = new Size(326, 38);
            menuItemShowChart_RDS.Text = "Показать диаграмму";
            // 
            // menuItemHelp_RDS
            // 
            menuItemHelp_RDS.DropDownItems.AddRange(new ToolStripItem[] { menuItemGuide_RDS, menuItemAbout_RDS });
            menuItemHelp_RDS.Name = "menuItemHelp_RDS";
            menuItemHelp_RDS.Size = new Size(120, 34);
            menuItemHelp_RDS.Text = "Справка ";
            // 
            // menuItemGuide_RDS
            // 
            menuItemGuide_RDS.Name = "menuItemGuide_RDS";
            menuItemGuide_RDS.Size = new Size(395, 38);
            menuItemGuide_RDS.Text = "Руководство пользователя ";
            // 
            // menuItemAbout_RDS
            // 
            menuItemAbout_RDS.Name = "menuItemAbout_RDS";
            menuItemAbout_RDS.Size = new Size(395, 38);
            menuItemAbout_RDS.Text = "О программе ";
            // 
            // toolStripLibrary_RDS
            // 
            toolStripLibrary_RDS.BackColor = Color.White;
            toolStripLibrary_RDS.Font = new Font("Segoe UI", 10F);
            toolStripLibrary_RDS.GripStyle = ToolStripGripStyle.Hidden;
            toolStripLibrary_RDS.ImageScalingSize = new Size(24, 24);
            toolStripLibrary_RDS.Items.AddRange(new ToolStripItem[] { toolStripButtonOpen_RDS, toolStripButtonSave_RDS, toolStripButtonAdd_RDS, toolStripButtonEdit_RDS, toolStripButtonDelete_RDS });
            toolStripLibrary_RDS.Location = new Point(0, 38);
            toolStripLibrary_RDS.Name = "toolStripLibrary_RDS";
            toolStripLibrary_RDS.Size = new Size(1406, 37);
            toolStripLibrary_RDS.TabIndex = 1;
            toolStripLibrary_RDS.Text = "toolStrip1";
            // 
            // toolStripButtonOpen_RDS
            // 
            toolStripButtonOpen_RDS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_RDS.Image = (Image)resources.GetObject("toolStripButtonOpen_RDS.Image");
            toolStripButtonOpen_RDS.ImageTransparentColor = Color.Magenta;
            toolStripButtonOpen_RDS.Name = "toolStripButtonOpen_RDS";
            toolStripButtonOpen_RDS.Size = new Size(93, 32);
            toolStripButtonOpen_RDS.Text = "Открыть";
            toolStripButtonOpen_RDS.ToolTipText = "Открыть CVS-файл";
            // 
            // toolStripButtonSave_RDS
            // 
            toolStripButtonSave_RDS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_RDS.Image = (Image)resources.GetObject("toolStripButtonSave_RDS.Image");
            toolStripButtonSave_RDS.ImageTransparentColor = Color.Magenta;
            toolStripButtonSave_RDS.Name = "toolStripButtonSave_RDS";
            toolStripButtonSave_RDS.Size = new Size(113, 32);
            toolStripButtonSave_RDS.Text = "Сохранить";
            toolStripButtonSave_RDS.ToolTipText = "Сохранить данные ";
            // 
            // toolStripButtonAdd_RDS
            // 
            toolStripButtonAdd_RDS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAdd_RDS.Image = (Image)resources.GetObject("toolStripButtonAdd_RDS.Image");
            toolStripButtonAdd_RDS.ImageTransparentColor = Color.Magenta;
            toolStripButtonAdd_RDS.Name = "toolStripButtonAdd_RDS";
            toolStripButtonAdd_RDS.Size = new Size(105, 32);
            toolStripButtonAdd_RDS.Text = "Добавить";
            toolStripButtonAdd_RDS.ToolTipText = "Добавить новую запись";
            // 
            // toolStripButtonEdit_RDS
            // 
            toolStripButtonEdit_RDS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEdit_RDS.Image = (Image)resources.GetObject("toolStripButtonEdit_RDS.Image");
            toolStripButtonEdit_RDS.ImageTransparentColor = Color.Magenta;
            toolStripButtonEdit_RDS.Name = "toolStripButtonEdit_RDS";
            toolStripButtonEdit_RDS.Size = new Size(106, 32);
            toolStripButtonEdit_RDS.Text = "Изменить";
            toolStripButtonEdit_RDS.ToolTipText = "Изменить выбранную запись ";
            // 
            // toolStripButtonDelete_RDS
            // 
            toolStripButtonDelete_RDS.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonDelete_RDS.Image = (Image)resources.GetObject("toolStripButtonDelete_RDS.Image");
            toolStripButtonDelete_RDS.ImageTransparentColor = Color.Magenta;
            toolStripButtonDelete_RDS.Name = "toolStripButtonDelete_RDS";
            toolStripButtonDelete_RDS.Size = new Size(89, 32);
            toolStripButtonDelete_RDS.Text = "Удалить";
            toolStripButtonDelete_RDS.ToolTipText = "Удалить выбранную запись";
            // 
            // tabControlLibrary_RDS
            // 
            tabControlLibrary_RDS.Controls.Add(tabPageBooks_RDS);
            tabControlLibrary_RDS.Controls.Add(tabPageReaders_RDS);
            tabControlLibrary_RDS.Controls.Add(tabPageLoans_RDS);
            tabControlLibrary_RDS.Dock = DockStyle.Fill;
            tabControlLibrary_RDS.Font = new Font("Segoe UI", 11F);
            tabControlLibrary_RDS.ItemSize = new Size(160, 40);
            tabControlLibrary_RDS.Location = new Point(0, 75);
            tabControlLibrary_RDS.Name = "tabControlLibrary_RDS";
            tabControlLibrary_RDS.SelectedIndex = 0;
            tabControlLibrary_RDS.Size = new Size(1406, 758);
            tabControlLibrary_RDS.SizeMode = TabSizeMode.Fixed;
            tabControlLibrary_RDS.TabIndex = 2;
            // 
            // tabPageBooks_RDS
            // 
            tabPageBooks_RDS.BackColor = Color.White;
            tabPageBooks_RDS.Controls.Add(dataGridViewBooks_RDS);
            tabPageBooks_RDS.Controls.Add(panelBooksSearch_RDS);
            tabPageBooks_RDS.Location = new Point(4, 44);
            tabPageBooks_RDS.Name = "tabPageBooks_RDS";
            tabPageBooks_RDS.Padding = new Padding(3);
            tabPageBooks_RDS.Size = new Size(1398, 710);
            tabPageBooks_RDS.TabIndex = 1;
            tabPageBooks_RDS.Text = "Книги";
            // 
            // tabPageReaders_RDS
            // 
            tabPageReaders_RDS.BackColor = Color.White;
            tabPageReaders_RDS.Controls.Add(dataGridViewReaders_RDS);
            tabPageReaders_RDS.Controls.Add(panelReadersSearch_RDS);
            tabPageReaders_RDS.Location = new Point(4, 44);
            tabPageReaders_RDS.Name = "tabPageReaders_RDS";
            tabPageReaders_RDS.Padding = new Padding(3);
            tabPageReaders_RDS.Size = new Size(1398, 710);
            tabPageReaders_RDS.TabIndex = 0;
            tabPageReaders_RDS.Text = "Читатели";
            // 
            // tabPageLoans_RDS
            // 
            tabPageLoans_RDS.BackColor = Color.White;
            tabPageLoans_RDS.Controls.Add(dataGridViewLoans_RDS);
            tabPageLoans_RDS.Controls.Add(panelLoans_RDS);
            tabPageLoans_RDS.Location = new Point(4, 44);
            tabPageLoans_RDS.Name = "tabPageLoans_RDS";
            tabPageLoans_RDS.Size = new Size(1398, 710);
            tabPageLoans_RDS.TabIndex = 2;
            tabPageLoans_RDS.Text = "Выдача книг";
            // 
            // panelBooksSearch_RDS
            // 
            panelBooksSearch_RDS.Controls.Add(buttonResetBooks_RDS);
            panelBooksSearch_RDS.Controls.Add(comboBoxBooksFilter_RDS);
            panelBooksSearch_RDS.Controls.Add(labelBooksFilter_RDS);
            panelBooksSearch_RDS.Controls.Add(textBoxBooksSearch_RDS);
            panelBooksSearch_RDS.Controls.Add(labelBooksSearch_RDS);
            panelBooksSearch_RDS.Dock = DockStyle.Top;
            panelBooksSearch_RDS.Location = new Point(3, 3);
            panelBooksSearch_RDS.Name = "panelBooksSearch_RDS";
            panelBooksSearch_RDS.Size = new Size(1392, 70);
            panelBooksSearch_RDS.TabIndex = 0;
            // 
            // labelBooksSearch_RDS
            // 
            labelBooksSearch_RDS.AutoSize = true;
            labelBooksSearch_RDS.Location = new Point(15, 23);
            labelBooksSearch_RDS.Name = "labelBooksSearch_RDS";
            labelBooksSearch_RDS.Size = new Size(140, 30);
            labelBooksSearch_RDS.TabIndex = 0;
            labelBooksSearch_RDS.Text = "Поиск книги";
            // 
            // textBoxBooksSearch_RDS
            // 
            textBoxBooksSearch_RDS.BorderStyle = BorderStyle.FixedSingle;
            textBoxBooksSearch_RDS.Location = new Point(161, 19);
            textBoxBooksSearch_RDS.Name = "textBoxBooksSearch_RDS";
            textBoxBooksSearch_RDS.PlaceholderText = "Введите название или автора ";
            textBoxBooksSearch_RDS.Size = new Size(314, 37);
            textBoxBooksSearch_RDS.TabIndex = 1;
            // 
            // labelBooksFilter_RDS
            // 
            labelBooksFilter_RDS.AutoSize = true;
            labelBooksFilter_RDS.Location = new Point(481, 23);
            labelBooksFilter_RDS.Name = "labelBooksFilter_RDS";
            labelBooksFilter_RDS.Size = new Size(93, 30);
            labelBooksFilter_RDS.TabIndex = 2;
            labelBooksFilter_RDS.Text = "Фильтр ";
            labelBooksFilter_RDS.Click += labelBooksFilter_RDS_Click;
            // 
            // comboBoxBooksFilter_RDS
            // 
            comboBoxBooksFilter_RDS.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBooksFilter_RDS.FormattingEnabled = true;
            comboBoxBooksFilter_RDS.Items.AddRange(new object[] { "Все книги", "Новые издания", "В наличии", "Выданные" });
            comboBoxBooksFilter_RDS.Location = new Point(569, 18);
            comboBoxBooksFilter_RDS.Name = "comboBoxBooksFilter_RDS";
            comboBoxBooksFilter_RDS.Size = new Size(200, 38);
            comboBoxBooksFilter_RDS.TabIndex = 3;
            comboBoxBooksFilter_RDS.SelectedIndexChanged += comboBoxBooksFilter_RDS_SelectedIndexChanged;
            // 
            // buttonResetBooks_RDS
            // 
            buttonResetBooks_RDS.BackColor = Color.FromArgb(37, 99, 235);
            buttonResetBooks_RDS.Cursor = Cursors.Hand;
            buttonResetBooks_RDS.FlatAppearance.BorderSize = 0;
            buttonResetBooks_RDS.FlatStyle = FlatStyle.Flat;
            buttonResetBooks_RDS.ForeColor = Color.White;
            buttonResetBooks_RDS.Location = new Point(787, 16);
            buttonResetBooks_RDS.Name = "buttonResetBooks_RDS";
            buttonResetBooks_RDS.Size = new Size(130, 40);
            buttonResetBooks_RDS.TabIndex = 4;
            buttonResetBooks_RDS.Text = "Сбросить";
            buttonResetBooks_RDS.UseVisualStyleBackColor = false;
            buttonResetBooks_RDS.Click += buttonResetBooks_RDS_Click;
            // 
            // dataGridViewBooks_RDS
            // 
            dataGridViewBooks_RDS.AllowUserToAddRows = false;
            dataGridViewBooks_RDS.AllowUserToDeleteRows = false;
            dataGridViewBooks_RDS.AllowUserToResizeColumns = false;
            dataGridViewBooks_RDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewBooks_RDS.BackgroundColor = Color.White;
            dataGridViewBooks_RDS.BorderStyle = BorderStyle.None;
            dataGridViewBooks_RDS.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewBooks_RDS.ColumnHeadersHeight = 45;
            dataGridViewBooks_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewBooks_RDS.Dock = DockStyle.Fill;
            dataGridViewBooks_RDS.EnableHeadersVisualStyles = false;
            dataGridViewBooks_RDS.GridColor = Color.FromArgb(226, 232, 240);
            dataGridViewBooks_RDS.Location = new Point(3, 73);
            dataGridViewBooks_RDS.MultiSelect = false;
            dataGridViewBooks_RDS.Name = "dataGridViewBooks_RDS";
            dataGridViewBooks_RDS.ReadOnly = true;
            dataGridViewBooks_RDS.RowHeadersVisible = false;
            dataGridViewBooks_RDS.RowHeadersWidth = 62;
            dataGridViewBooks_RDS.RowTemplate.Height = 40;
            dataGridViewBooks_RDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBooks_RDS.Size = new Size(1392, 634);
            dataGridViewBooks_RDS.TabIndex = 1;
            dataGridViewBooks_RDS.CellContentClick += dataGridViewBooks_RDS_CellContentClick;
            // 
            // panelReadersSearch_RDS
            // 
            panelReadersSearch_RDS.Controls.Add(buttonResetReaders_RDS);
            panelReadersSearch_RDS.Controls.Add(textBoxReadersSearch_RDS);
            panelReadersSearch_RDS.Controls.Add(labelReadersSearch_RDS);
            panelReadersSearch_RDS.Dock = DockStyle.Top;
            panelReadersSearch_RDS.Location = new Point(3, 3);
            panelReadersSearch_RDS.Name = "panelReadersSearch_RDS";
            panelReadersSearch_RDS.Size = new Size(1392, 70);
            panelReadersSearch_RDS.TabIndex = 0;
            // 
            // labelReadersSearch_RDS
            // 
            labelReadersSearch_RDS.AutoSize = true;
            labelReadersSearch_RDS.Location = new Point(13, 21);
            labelReadersSearch_RDS.Name = "labelReadersSearch_RDS";
            labelReadersSearch_RDS.Size = new Size(177, 30);
            labelReadersSearch_RDS.TabIndex = 0;
            labelReadersSearch_RDS.Text = "Поиск читателя ";
            labelReadersSearch_RDS.Click += labelReadersSearch_RDS_Click;
            // 
            // textBoxReadersSearch_RDS
            // 
            textBoxReadersSearch_RDS.Location = new Point(182, 18);
            textBoxReadersSearch_RDS.Name = "textBoxReadersSearch_RDS";
            textBoxReadersSearch_RDS.PlaceholderText = "Введите ФИО или номер билета ";
            textBoxReadersSearch_RDS.Size = new Size(354, 37);
            textBoxReadersSearch_RDS.TabIndex = 1;
            textBoxReadersSearch_RDS.TextChanged += textBoxReadersSearch_RDS_TextChanged;
            // 
            // buttonResetReaders_RDS
            // 
            buttonResetReaders_RDS.Location = new Point(542, 21);
            buttonResetReaders_RDS.Name = "buttonResetReaders_RDS";
            buttonResetReaders_RDS.Size = new Size(124, 34);
            buttonResetReaders_RDS.TabIndex = 2;
            buttonResetReaders_RDS.Text = "Сбросить";
            buttonResetReaders_RDS.UseVisualStyleBackColor = true;
            buttonResetReaders_RDS.Click += buttonResetReaders_RDS_Click;
            // 
            // dataGridViewReaders_RDS
            // 
            dataGridViewReaders_RDS.AllowUserToAddRows = false;
            dataGridViewReaders_RDS.AllowUserToDeleteRows = false;
            dataGridViewReaders_RDS.AllowUserToResizeColumns = false;
            dataGridViewReaders_RDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReaders_RDS.BackgroundColor = Color.White;
            dataGridViewReaders_RDS.BorderStyle = BorderStyle.None;
            dataGridViewReaders_RDS.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewReaders_RDS.ColumnHeadersHeight = 45;
            dataGridViewReaders_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewReaders_RDS.Dock = DockStyle.Fill;
            dataGridViewReaders_RDS.EnableHeadersVisualStyles = false;
            dataGridViewReaders_RDS.GridColor = Color.FromArgb(226, 232, 240);
            dataGridViewReaders_RDS.Location = new Point(3, 73);
            dataGridViewReaders_RDS.MultiSelect = false;
            dataGridViewReaders_RDS.Name = "dataGridViewReaders_RDS";
            dataGridViewReaders_RDS.ReadOnly = true;
            dataGridViewReaders_RDS.RowHeadersVisible = false;
            dataGridViewReaders_RDS.RowHeadersWidth = 62;
            dataGridViewReaders_RDS.RowTemplate.Height = 40;
            dataGridViewReaders_RDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReaders_RDS.Size = new Size(1392, 634);
            dataGridViewReaders_RDS.TabIndex = 1;
            dataGridViewReaders_RDS.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panelLoans_RDS
            // 
            panelLoans_RDS.Controls.Add(comboBoxLoansFilter_RDS);
            panelLoans_RDS.Controls.Add(labelLoansFilter_RDS);
            panelLoans_RDS.Controls.Add(buttonReturnBook_RDS);
            panelLoans_RDS.Controls.Add(buttonIssueBook_RDS);
            panelLoans_RDS.Dock = DockStyle.Top;
            panelLoans_RDS.Location = new Point(0, 0);
            panelLoans_RDS.Name = "panelLoans_RDS";
            panelLoans_RDS.Size = new Size(1398, 70);
            panelLoans_RDS.TabIndex = 0;
            // 
            // buttonIssueBook_RDS
            // 
            buttonIssueBook_RDS.BackColor = Color.FromArgb(37, 99, 235);
            buttonIssueBook_RDS.Cursor = Cursors.Hand;
            buttonIssueBook_RDS.FlatAppearance.BorderSize = 0;
            buttonIssueBook_RDS.FlatStyle = FlatStyle.Flat;
            buttonIssueBook_RDS.ForeColor = Color.White;
            buttonIssueBook_RDS.Location = new Point(8, 20);
            buttonIssueBook_RDS.Name = "buttonIssueBook_RDS";
            buttonIssueBook_RDS.Size = new Size(170, 40);
            buttonIssueBook_RDS.TabIndex = 0;
            buttonIssueBook_RDS.Text = "Выдать книгу";
            buttonIssueBook_RDS.UseVisualStyleBackColor = false;
            buttonIssueBook_RDS.Click += buttonIssueBook_RDS_Click;
            // 
            // buttonReturnBook_RDS
            // 
            buttonReturnBook_RDS.BackColor = Color.FromArgb(22, 163, 74);
            buttonReturnBook_RDS.Cursor = Cursors.Hand;
            buttonReturnBook_RDS.FlatAppearance.BorderSize = 0;
            buttonReturnBook_RDS.FlatStyle = FlatStyle.Flat;
            buttonReturnBook_RDS.ForeColor = Color.White;
            buttonReturnBook_RDS.Location = new Point(198, 20);
            buttonReturnBook_RDS.Name = "buttonReturnBook_RDS";
            buttonReturnBook_RDS.Size = new Size(170, 40);
            buttonReturnBook_RDS.TabIndex = 1;
            buttonReturnBook_RDS.Text = "Вернуть книгу";
            buttonReturnBook_RDS.UseVisualStyleBackColor = false;
            // 
            // labelLoansFilter_RDS
            // 
            labelLoansFilter_RDS.AutoSize = true;
            labelLoansFilter_RDS.Location = new Point(386, 23);
            labelLoansFilter_RDS.Name = "labelLoansFilter_RDS";
            labelLoansFilter_RDS.Size = new Size(77, 30);
            labelLoansFilter_RDS.TabIndex = 2;
            labelLoansFilter_RDS.Text = "Статус";
            // 
            // comboBoxLoansFilter_RDS
            // 
            comboBoxLoansFilter_RDS.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLoansFilter_RDS.FormattingEnabled = true;
            comboBoxLoansFilter_RDS.Items.AddRange(new object[] { "Все записи", "Выданные ", "Возвращённые", "Просроченные " });
            comboBoxLoansFilter_RDS.Location = new Point(469, 20);
            comboBoxLoansFilter_RDS.Name = "comboBoxLoansFilter_RDS";
            comboBoxLoansFilter_RDS.Size = new Size(182, 38);
            comboBoxLoansFilter_RDS.TabIndex = 3;
            // 
            // dataGridViewLoans_RDS
            // 
            dataGridViewLoans_RDS.AllowUserToAddRows = false;
            dataGridViewLoans_RDS.AllowUserToDeleteRows = false;
            dataGridViewLoans_RDS.AllowUserToResizeColumns = false;
            dataGridViewLoans_RDS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLoans_RDS.BackgroundColor = Color.White;
            dataGridViewLoans_RDS.BorderStyle = BorderStyle.None;
            dataGridViewLoans_RDS.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewLoans_RDS.ColumnHeadersHeight = 45;
            dataGridViewLoans_RDS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewLoans_RDS.Dock = DockStyle.Fill;
            dataGridViewLoans_RDS.EnableHeadersVisualStyles = false;
            dataGridViewLoans_RDS.GridColor = Color.FromArgb(226, 232, 240);
            dataGridViewLoans_RDS.Location = new Point(0, 70);
            dataGridViewLoans_RDS.MultiSelect = false;
            dataGridViewLoans_RDS.Name = "dataGridViewLoans_RDS";
            dataGridViewLoans_RDS.ReadOnly = true;
            dataGridViewLoans_RDS.RowHeadersVisible = false;
            dataGridViewLoans_RDS.RowHeadersWidth = 62;
            dataGridViewLoans_RDS.RowTemplate.Height = 40;
            dataGridViewLoans_RDS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLoans_RDS.Size = new Size(1398, 640);
            dataGridViewLoans_RDS.TabIndex = 1;
            dataGridViewLoans_RDS.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // FormMain_RDS
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1406, 833);
            Controls.Add(tabControlLibrary_RDS);
            Controls.Add(toolStripLibrary_RDS);
            Controls.Add(menuStripLibrary_RDS);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = menuStripLibrary_RDS;
            MinimumSize = new Size(1098, 721);
            Name = "FormMain_RDS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Библиотека | Спринт 7 | Вариант 4";
            menuStripLibrary_RDS.ResumeLayout(false);
            menuStripLibrary_RDS.PerformLayout();
            toolStripLibrary_RDS.ResumeLayout(false);
            toolStripLibrary_RDS.PerformLayout();
            tabControlLibrary_RDS.ResumeLayout(false);
            tabPageBooks_RDS.ResumeLayout(false);
            tabPageReaders_RDS.ResumeLayout(false);
            tabPageLoans_RDS.ResumeLayout(false);
            panelBooksSearch_RDS.ResumeLayout(false);
            panelBooksSearch_RDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_RDS).EndInit();
            panelReadersSearch_RDS.ResumeLayout(false);
            panelReadersSearch_RDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReaders_RDS).EndInit();
            panelLoans_RDS.ResumeLayout(false);
            panelLoans_RDS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLoans_RDS).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripLibrary_RDS;
        private ToolStripMenuItem ToolStripMenuItem_RDS;
        private ToolStripMenuItem menuItemEdit_RDS;
        private ToolStripMenuItem menuItemStatistics_RDS;
        private ToolStripMenuItem menuItemHelp_RDS;
        private ToolStripMenuItem menuItemOpenFile_RDS;
        private ToolStripMenuItem menuItemSaveFile_RDS;
        private ToolStripMenuItem menuItemSaveAs_RDS;
        private ToolStripMenuItem menuItemExit;
        private ToolStripMenuItem menuItemAdd_RDS;
        private ToolStripMenuItem menuItemEditRecord_RDS;
        private ToolStripMenuItem menuItemDelete_RDS;
        private ToolStripMenuItem menuItemShowStatistics_RDS;
        private ToolStripMenuItem menuItemShowChart_RDS;
        private ToolStripMenuItem menuItemGuide_RDS;
        private ToolStripMenuItem menuItemAbout_RDS;
        private ToolStrip toolStripLibrary_RDS;
        private ToolStripButton toolStripButtonOpen_RDS;
        private ToolStripButton toolStripButtonSave_RDS;
        private ToolStripButton toolStripButtonAdd_RDS;
        private ToolStripButton toolStripButtonEdit_RDS;
        private ToolStripButton toolStripButtonDelete_RDS;
        private TabControl tabControlLibrary_RDS;
        private TabPage tabPageReaders_RDS;
        private TabPage tabPageBooks_RDS;
        private TabPage tabPageLoans_RDS;
        private Panel panelBooksSearch_RDS;
        private Button buttonResetBooks_RDS;
        private ComboBox comboBoxBooksFilter_RDS;
        private Label labelBooksFilter_RDS;
        private TextBox textBoxBooksSearch_RDS;
        private Label labelBooksSearch_RDS;
        private DataGridView dataGridViewBooks_RDS;
        private Panel panelReadersSearch_RDS;
        private TextBox textBoxReadersSearch_RDS;
        private Label labelReadersSearch_RDS;
        private Button buttonResetReaders_RDS;
        private DataGridView dataGridViewReaders_RDS;
        private DataGridView dataGridViewLoans_RDS;
        private Panel panelLoans_RDS;
        private ComboBox comboBoxLoansFilter_RDS;
        private Label labelLoansFilter_RDS;
        private Button buttonReturnBook_RDS;
        private Button buttonIssueBook_RDS;
    }
}
