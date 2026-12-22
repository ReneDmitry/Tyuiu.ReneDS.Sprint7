using Tyuiu.ReneDS.Sprint7.Project.V4.Lib;

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    public partial class FormBook_RDS : Form
    {
        private DataService ds = new DataService();
        private Book? book;

        public FormBook_RDS()
        {
            InitializeComponent();
            textBoxYear_RDS.Text = DateTime.Today.Year.ToString();
            textBoxPrice_RDS.Text = "0";
        }

        public FormBook_RDS(DataService service, Book? old) : this()
        {
            ds = service;
            book = old;
            Text = old == null ? "Добавить книгу" : "Изменить книгу";
            if (old != null)
            {
                textBoxTitle_RDS.Text = old.Title;
                textBoxAuthor_RDS.Text = old.Author;
                textBoxYear_RDS.Text = old.Year.ToString();
                textBoxPrice_RDS.Text = old.Price.ToString();
                checkBoxNewEdition_RDS.Checked = old.IsNew;
                textBoxAnnotation_RDS.Text = old.Annotation;
            }
        }

        private void Done_Click(object? sender, EventArgs e)
        {
            try
            {
                Book value = new Book();
                if (book != null) value.Id = book.Id;
                value.Title = textBoxTitle_RDS.Text.Trim();
                value.Author = textBoxAuthor_RDS.Text.Trim();
                value.Year = Convert.ToInt32(textBoxYear_RDS.Text);
                value.Price = Convert.ToDecimal(textBoxPrice_RDS.Text);
                value.IsNew = checkBoxNewEdition_RDS.Checked;
                value.Annotation = textBoxAnnotation_RDS.Text;
                if (book == null) ds.AddBook(value);
                else ds.UpdateBook(value);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка ввода"); }
        }
    }
}
