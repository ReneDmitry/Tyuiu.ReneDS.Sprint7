#nullable enable

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    partial class FormIssue_RDS
    {
        private System.ComponentModel.IContainer? components;
        private Label labelBook_RDS = null!;
        private ComboBox comboBoxBook_RDS = null!;
        private Label labelReader_RDS = null!;
        private ComboBox comboBoxReader_RDS = null!;
        private Label labelIssue_RDS = null!;
        private DateTimePicker dateTimePickerIssue_RDS = null!;
        private Label labelDue_RDS = null!;
        private DateTimePicker dateTimePickerDue_RDS = null!;
        private Button buttonDone_RDS = null!;
        private Button buttonCancel_RDS = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelBook_RDS = new Label();
            comboBoxBook_RDS = new ComboBox();
            labelReader_RDS = new Label();
            comboBoxReader_RDS = new ComboBox();
            labelIssue_RDS = new Label();
            dateTimePickerIssue_RDS = new DateTimePicker();
            labelDue_RDS = new Label();
            dateTimePickerDue_RDS = new DateTimePicker();
            buttonDone_RDS = new Button();
            buttonCancel_RDS = new Button();
            SuspendLayout();
            labelBook_RDS.Name = "labelBook_RDS";
            labelBook_RDS.Text = "Книга";
            labelBook_RDS.AutoSize = true;
            labelBook_RDS.Location = new Point(12, 16);
            comboBoxBook_RDS.Name = "comboBoxBook_RDS";
            comboBoxBook_RDS.Location = new Point(128, 12);
            comboBoxBook_RDS.Width = 310;
            comboBoxBook_RDS.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBook_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelReader_RDS.Name = "labelReader_RDS";
            labelReader_RDS.Text = "Читатель";
            labelReader_RDS.AutoSize = true;
            labelReader_RDS.Location = new Point(12, 50);
            comboBoxReader_RDS.Name = "comboBoxReader_RDS";
            comboBoxReader_RDS.Location = new Point(128, 46);
            comboBoxReader_RDS.Width = 310;
            comboBoxReader_RDS.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxReader_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelIssue_RDS.Name = "labelIssue_RDS";
            labelIssue_RDS.Text = "Дата выдачи";
            labelIssue_RDS.AutoSize = true;
            labelIssue_RDS.Location = new Point(12, 84);
            dateTimePickerIssue_RDS.Name = "dateTimePickerIssue_RDS";
            dateTimePickerIssue_RDS.Location = new Point(128, 80);
            dateTimePickerIssue_RDS.Width = 150;
            dateTimePickerIssue_RDS.Format = DateTimePickerFormat.Short;
            labelDue_RDS.Name = "labelDue_RDS";
            labelDue_RDS.Text = "Сдать до";
            labelDue_RDS.AutoSize = true;
            labelDue_RDS.Location = new Point(12, 118);
            dateTimePickerDue_RDS.Name = "dateTimePickerDue_RDS";
            dateTimePickerDue_RDS.Location = new Point(128, 114);
            dateTimePickerDue_RDS.Width = 150;
            dateTimePickerDue_RDS.Format = DateTimePickerFormat.Short;
            buttonDone_RDS.Name = "buttonDone_RDS";
            buttonDone_RDS.UseVisualStyleBackColor = true;
            buttonDone_RDS.Text = "Выдать";
            buttonDone_RDS.Size = new Size(100, 29);
            buttonDone_RDS.Click += Done_Click;
            buttonCancel_RDS.Name = "buttonCancel_RDS";
            buttonCancel_RDS.UseVisualStyleBackColor = true;
            buttonCancel_RDS.Text = "Отмена";
            buttonCancel_RDS.Size = new Size(90, 29);
            buttonDone_RDS.Location = new Point(238, 153);
            buttonCancel_RDS.Location = new Point(348, 153);
            buttonDone_RDS.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel_RDS.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel_RDS.DialogResult = DialogResult.Cancel;
            AcceptButton = buttonDone_RDS;
            CancelButton = buttonCancel_RDS;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 194);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FormIssue_RDS";
            Text = "Выдача книги";
            Controls.AddRange(new Control[] { labelBook_RDS, comboBoxBook_RDS, labelReader_RDS, comboBoxReader_RDS, labelIssue_RDS, dateTimePickerIssue_RDS, labelDue_RDS, dateTimePickerDue_RDS, buttonDone_RDS, buttonCancel_RDS });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
