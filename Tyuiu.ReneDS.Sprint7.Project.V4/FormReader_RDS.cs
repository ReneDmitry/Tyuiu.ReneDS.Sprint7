using Tyuiu.ReneDS.Sprint7.Project.V4.Lib;

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    public partial class FormReader_RDS : Form
    {
        private DataService ds = new DataService();
        private Reader? reader;

        public FormReader_RDS()
        {
            InitializeComponent();
        }

        public FormReader_RDS(DataService service, Reader? old) : this()
        {
            ds = service;
            reader = old;
            Text = old == null ? "Добавить читателя" : "Изменить читателя";
            if (old != null)
            {
                textBoxTicket_RDS.Text = old.TicketNumber;
                textBoxTicket_RDS.ReadOnly = true;
                textBoxFullName_RDS.Text = old.FullName;
                textBoxAddress_RDS.Text = old.Address;
                textBoxPhone_RDS.Text = old.Phone;
            }
        }

        private void Done_Click(object? sender, EventArgs e)
        {
            try
            {
                Reader value = new Reader();
                value.TicketNumber = textBoxTicket_RDS.Text.Trim();
                value.FullName = textBoxFullName_RDS.Text.Trim();
                value.Address = textBoxAddress_RDS.Text;
                value.Phone = textBoxPhone_RDS.Text;
                if (reader == null) ds.AddReader(value);
                else ds.UpdateReader(value);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка ввода"); }
        }
    }
}
