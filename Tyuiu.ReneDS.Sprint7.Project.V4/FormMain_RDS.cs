using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.ReneDS.Sprint7.Project.V4.Lib;

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    public partial class FormMain_RDS : Form
    {
        private readonly DataService ds = new DataService();
        private readonly LibraryQueries query;
        private string folder = "";
        private bool changed;
        private bool loaded;

        public FormMain_RDS()
        {
            InitializeComponent();
            query = new LibraryQueries(ds);
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            AddColumn(dataGridViewBooks_RDS, "ID", "№", typeof(int), 40);
            AddColumn(dataGridViewBooks_RDS, "Title", "Название", typeof(string), 170);
            AddColumn(dataGridViewBooks_RDS, "Author", "Автор", typeof(string), 125);
            AddColumn(dataGridViewBooks_RDS, "Year", "Год", typeof(int), 50);
            AddColumn(dataGridViewBooks_RDS, "Price", "Цена, руб.", typeof(decimal), 75);
            AddColumn(dataGridViewBooks_RDS, "Edition", "Новое издание", typeof(bool), 85);
            AddColumn(dataGridViewBooks_RDS, "Status", "Статус", typeof(string), 90);

            AddColumn(dataGridViewReaders_RDS, "Ticket", "Билет", typeof(string), 75);
            AddColumn(dataGridViewReaders_RDS, "FullName", "ФИО", typeof(string), 150);
            AddColumn(dataGridViewReaders_RDS, "Address", "Адрес", typeof(string), 150);
            AddColumn(dataGridViewReaders_RDS, "Phone", "Телефон", typeof(string), 120);
            AddColumn(dataGridViewReaders_RDS, "Count", "Книг на руках", typeof(int), 85);

            AddColumn(dataGridViewLoans_RDS, "Id", "№", typeof(int), 40);
            AddColumn(dataGridViewLoans_RDS, "Book", "Книга", typeof(string), 140);
            AddColumn(dataGridViewLoans_RDS, "Reader", "Читатель", typeof(string), 120);
            AddColumn(dataGridViewLoans_RDS, "Issue", "Выдана", typeof(DateTime), 85);
            AddColumn(dataGridViewLoans_RDS, "Due", "Сдать до", typeof(DateTime), 85);
            AddColumn(dataGridViewLoans_RDS, "Return", "Возврат", typeof(DateTime), 85);
            AddColumn(dataGridViewLoans_RDS, "Status", "Статус", typeof(string), 95);

            comboBoxBooksFilter_RDS.SelectedIndex = 0;
            comboBoxLoansFilter_RDS.SelectedIndex = 0;
            chartBooks_RDS.Series[0].ChartType = SeriesChartType.Column;
            chartBooks_RDS.Series[0].IsXValueIndexed = true;
            chartBooks_RDS.Series[0].IsValueShownAsLabel = true;
            chartBooks_RDS.ChartAreas[0].AxisY.Minimum = 0;
            chartBooks_RDS.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartBooks_RDS.ChartAreas[0].AxisX.Interval = 1;
            loaded = true;
            ShowData();
        }

        private void AddColumn(DataGridView grid, string name, string title, Type type, float weight)
        {
            DataGridViewColumn column;
            if (type == typeof(bool))
                column = new DataGridViewCheckBoxColumn();
            else
                column = new DataGridViewTextBoxColumn();

            column.Name = "column" + name + "_RDS";
            column.HeaderText = title;
            column.ValueType = type;
            column.FillWeight = weight;
            column.MinimumWidth = 45;
            column.SortMode = DataGridViewColumnSortMode.Automatic;
            if (type == typeof(DateTime)) column.DefaultCellStyle.Format = "dd.MM.yyyy";
            if (type == typeof(decimal)) column.DefaultCellStyle.Format = "0.00";
            grid.Columns.Add(column);
        }

        private void ShowBooks()
        {
            dataGridViewBooks_RDS.Rows.Clear();
            foreach (Book book in query.FindBooks(textBoxBooksSearch_RDS.Text, comboBoxBooksFilter_RDS.SelectedIndex))
            {
                string status = ds.IsAvailable(book.Id) ? "В наличии" : "Выдана";
                int i = dataGridViewBooks_RDS.Rows.Add(book.Id, book.Title, book.Author, book.Year,
                    book.Price, book.IsNew, status);
                dataGridViewBooks_RDS.Rows[i].Tag = book;
                dataGridViewBooks_RDS.Rows[i].Cells[1].ToolTipText = book.Annotation;
            }
        }

        private void ShowReaders()
        {
            dataGridViewReaders_RDS.Rows.Clear();
            foreach (Reader reader in query.FindReaders(textBoxReadersSearch_RDS.Text))
            {
                int count = 0;
                foreach (Loan loan in ds.Loans)
                    if (loan.TicketNumber == reader.TicketNumber && loan.ReturnDate == null)
                        count++;
                int i = dataGridViewReaders_RDS.Rows.Add(reader.TicketNumber, reader.FullName,
                    reader.Address, reader.Phone, count);
                dataGridViewReaders_RDS.Rows[i].Tag = reader;
            }
        }

        private void ShowLoans()
        {
            dataGridViewLoans_RDS.Rows.Clear();
            foreach (Loan loan in query.FindLoans(comboBoxLoansFilter_RDS.SelectedIndex, DateTime.Today))
            {
                string title = "";
                string reader = "";
                foreach (Book b in ds.Books)
                    if (b.Id == loan.BookId) title = b.Title;
                foreach (Reader r in ds.Readers)
                    if (r.TicketNumber == loan.TicketNumber) reader = r.FullName;

                int i = dataGridViewLoans_RDS.Rows.Add(loan.Id, title, reader, loan.IssueDate,
                    loan.DueDate, loan.ReturnDate, LibraryQueries.Status(loan, DateTime.Today));
                dataGridViewLoans_RDS.Rows[i].Tag = loan;
            }
        }

        private void ShowStatistics()
        {
            LibrarySummary result = query.Statistics(DateTime.Today);
            labelStatistics_RDS.Text =
                $"Книг: {result.Count}     В наличии: {result.Available}     Читателей: {result.Readers}     Просрочено: {result.Overdue}\n" +
                $"Сумма: {result.Total:0.00} руб.     Средняя: {result.Average:0.00}     Мин: {result.Min:0.00}     Макс: {result.Max:0.00}";
            Series series = chartBooks_RDS.Series[0];
            series.Points.Clear();
            series.Points.AddXY("В наличии", result.Available);
            series.Points.AddXY("Выданы в срок", result.Count - result.Available - result.Overdue);
            series.Points.AddXY("Просрочены", result.Overdue);
            chartBooks_RDS.ChartAreas[0].RecalculateAxesScale();
        }

        private void ShowData()
        {
            ShowBooks();
            ShowReaders();
            ShowLoans();
            ShowStatistics();
            Tabs_Changed(this, EventArgs.Empty);
            Text = "Библиотека | Спринт 7 | Вариант 4" + (changed ? " *" : "");
        }

        private void BooksFilter_Changed(object? sender, EventArgs e)
        {
            if (loaded) ShowBooks();
        }

        private void FindBooks_Click(object? sender, EventArgs e) { ShowBooks(); }
        private void ResetBooks_Click(object? sender, EventArgs e)
        {
            textBoxBooksSearch_RDS.Clear();
            comboBoxBooksFilter_RDS.SelectedIndex = 0;
            ShowBooks();
        }
        private void FindReaders_Click(object? sender, EventArgs e) { ShowReaders(); }
        private void ResetReaders_Click(object? sender, EventArgs e)
        {
            textBoxReadersSearch_RDS.Clear();
            ShowReaders();
        }
        private void LoansFilter_Changed(object? sender, EventArgs e)
        {
            if (loaded) ShowLoans();
        }
        private void Tabs_Changed(object? sender, EventArgs e)
        {
            bool history = tabControlLibrary_RDS.SelectedTab == tabPageLoans_RDS;
            buttonEdit_RDS.Enabled = buttonDelete_RDS.Enabled = !history;
            buttonAdd_RDS.Text = history ? "Выдать" : "Добавить";
        }

        private void AfterEdit()
        {
            changed = true;
            textBoxBooksSearch_RDS.Clear();
            comboBoxBooksFilter_RDS.SelectedIndex = 0;
            textBoxReadersSearch_RDS.Clear();
            comboBoxLoansFilter_RDS.SelectedIndex = 0;
            ShowData();
        }

        private void Add_Click(object? sender, EventArgs e)
        {
            if (tabControlLibrary_RDS.SelectedTab == tabPageBooks_RDS)
            {
                using FormBook_RDS form = new FormBook_RDS(ds, null);
                if (form.ShowDialog(this) == DialogResult.OK) AfterEdit();
            }
            else if (tabControlLibrary_RDS.SelectedTab == tabPageReaders_RDS)
            {
                using FormReader_RDS form = new FormReader_RDS(ds, null);
                if (form.ShowDialog(this) == DialogResult.OK) AfterEdit();
            }
            else Issue_Click(sender, e);
        }

        private void Edit_Click(object? sender, EventArgs e)
        {
            if (tabControlLibrary_RDS.SelectedTab == tabPageBooks_RDS &&
                dataGridViewBooks_RDS.CurrentRow?.Tag is Book book)
            {
                using FormBook_RDS form = new FormBook_RDS(ds, book);
                if (form.ShowDialog(this) == DialogResult.OK) AfterEdit();
            }
            else if (tabControlLibrary_RDS.SelectedTab == tabPageReaders_RDS &&
                dataGridViewReaders_RDS.CurrentRow?.Tag is Reader reader)
            {
                using FormReader_RDS form = new FormReader_RDS(ds, reader);
                if (form.ShowDialog(this) == DialogResult.OK) AfterEdit();
            }
            else MessageBox.Show("Выберите запись.");
        }

        private void Delete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (tabControlLibrary_RDS.SelectedTab == tabPageBooks_RDS &&
                    dataGridViewBooks_RDS.CurrentRow?.Tag is Book book)
                {
                    if (MessageBox.Show("Удалить книгу?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                    ds.DeleteBook(book.Id);
                }
                else if (tabControlLibrary_RDS.SelectedTab == tabPageReaders_RDS &&
                    dataGridViewReaders_RDS.CurrentRow?.Tag is Reader reader)
                {
                    if (MessageBox.Show("Удалить читателя?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                    ds.DeleteReader(reader.TicketNumber);
                }
                else { MessageBox.Show("Выберите запись."); return; }
                AfterEdit();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        private void Issue_Click(object? sender, EventArgs e)
        {
            using FormIssue_RDS form = new FormIssue_RDS(ds);
            if (form.ShowDialog(this) == DialogResult.OK) AfterEdit();
        }

        private void Return_Click(object? sender, EventArgs e)
        {
            if (dataGridViewLoans_RDS.CurrentRow?.Tag is not Loan loan)
            {
                MessageBox.Show("Выберите запись о выдаче.");
                return;
            }
            if (loan.ReturnDate != null)
            {
                MessageBox.Show("Книга уже возвращена.");
                return;
            }
            try
            {
                ds.ReturnBook(loan.Id, DateTime.Today);
                AfterEdit();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        private void Open_Click(object? sender, EventArgs e)
        {
            if (!ConfirmSave()) return;
            using FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "Выберите папку с Books.csv, Readers.csv и Loans.csv";
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    ds.Load(dialog.SelectedPath);
                    folder = dialog.SelectedPath;
                    changed = false;
                    textBoxBooksSearch_RDS.Clear();
                    textBoxReadersSearch_RDS.Clear();
                    comboBoxBooksFilter_RDS.SelectedIndex = 0;
                    comboBoxLoansFilter_RDS.SelectedIndex = 0;
                    ShowData();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка открытия"); }
            }
        }

        private bool SaveData(bool saveAs)
        {
            string path = folder;
            if (saveAs || path == "")
            {
                using FolderBrowserDialog dialog = new FolderBrowserDialog();
                dialog.Description = "Выберите папку для сохранения CSV";
                if (dialog.ShowDialog(this) != DialogResult.OK) return false;
                path = dialog.SelectedPath;
                if (File.Exists(Path.Combine(path, "Books.csv")) ||
                    File.Exists(Path.Combine(path, "Readers.csv")) ||
                    File.Exists(Path.Combine(path, "Loans.csv")))
                    if (MessageBox.Show("Перезаписать файлы CSV?", "Сохранение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return false;
            }
            try
            {
                ds.Save(path);
                folder = path;
                changed = false;
                ShowData();
                MessageBox.Show("Данные сохранены.");
                return true;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка сохранения"); return false; }
        }

        private bool ConfirmSave()
        {
            if (!changed) return true;
            DialogResult result = MessageBox.Show("Сохранить изменения?", "Библиотека", MessageBoxButtons.YesNoCancel);
            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.Yes) return SaveData(false);
            return true;
        }

        private void Save_Click(object? sender, EventArgs e) { SaveData(false); }
        private void SaveAs_Click(object? sender, EventArgs e) { SaveData(true); }
        private void Exit_Click(object? sender, EventArgs e) { Close(); }
        private void FormMain_Closing(object? sender, FormClosingEventArgs e) { e.Cancel = !ConfirmSave(); }
        private void Statistics_Click(object? sender, EventArgs e)
        {
            tabControlLibrary_RDS.SelectedTab = tabPageBooks_RDS;
            ShowStatistics();
        }
        private void About_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Спринт 7. Вариант 4. Библиотека.\nУчёт книг, читателей и выдачи.\nTyuiu.ReneDS.Sprint7", "О программе");
        }
        private void Guide_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("1. Откройте папку с тремя CSV через меню Файл.\n" +
                "2. Выберите вкладку, добавьте или измените записи.\n" +
                "3. Для поиска укажите текст и нажмите Найти. Столбцы сортируются по нажатию на заголовок.\n" +
                "4. Выдача и возврат выполняются на третьей вкладке.\n" +
                "5. Статистика всего каталога находится под таблицей книг.\n" +
                "6. Нажмите Сохранить для записи данных в CSV. Записи с историей выдач удалить нельзя.",
                "Руководство пользователя");
        }
    }
}
