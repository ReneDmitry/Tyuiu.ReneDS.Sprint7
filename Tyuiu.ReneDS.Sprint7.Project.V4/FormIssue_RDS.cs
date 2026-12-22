using Tyuiu.ReneDS.Sprint7.Project.V4.Lib;

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    public partial class FormIssue_RDS : Form
    {
        private DataService ds = new DataService();
        private List<Book> available = new List<Book>();
        private List<Reader> readers = new List<Reader>();

        public FormIssue_RDS()
        {
            InitializeComponent();
            dateTimePickerIssue_RDS.Value = DateTime.Today;
            dateTimePickerIssue_RDS.MaxDate = DateTime.Today;
            dateTimePickerDue_RDS.Value = DateTime.Today.AddDays(14);
        }

        public FormIssue_RDS(DataService service) : this()
        {
            ds = service;
            foreach (Book b in ds.Books)
            {
                if (ds.IsAvailable(b.Id))
                {
                    available.Add(b);
                    comboBoxBook_RDS.Items.Add(b.Title + " (№ " + b.Id + ")");
                }
            }
            foreach (Reader r in ds.Readers)
            {
                readers.Add(r);
                comboBoxReader_RDS.Items.Add(r.FullName + " (" + r.TicketNumber + ")");
            }
            if (available.Count > 0) comboBoxBook_RDS.SelectedIndex = 0;
            if (readers.Count > 0) comboBoxReader_RDS.SelectedIndex = 0;
        }

        private void Done_Click(object? sender, EventArgs e)
        {
            if (comboBoxBook_RDS.SelectedIndex < 0 || comboBoxReader_RDS.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите доступную книгу и читателя.");
                return;
            }
            try
            {
                int bookId = available[comboBoxBook_RDS.SelectedIndex].Id;
                string ticket = readers[comboBoxReader_RDS.SelectedIndex].TicketNumber;
                ds.IssueBook(bookId, ticket, dateTimePickerIssue_RDS.Value, dateTimePickerDue_RDS.Value);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка выдачи"); }
        }
    }
}
