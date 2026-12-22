#nullable enable

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    partial class FormReader_RDS
    {
        private System.ComponentModel.IContainer? components;
        private Label labelTicket_RDS = null!;
        private TextBox textBoxTicket_RDS = null!;
        private Label labelFullName_RDS = null!;
        private TextBox textBoxFullName_RDS = null!;
        private Label labelAddress_RDS = null!;
        private TextBox textBoxAddress_RDS = null!;
        private Label labelPhone_RDS = null!;
        private TextBox textBoxPhone_RDS = null!;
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
            labelTicket_RDS = new Label();
            textBoxTicket_RDS = new TextBox();
            labelFullName_RDS = new Label();
            textBoxFullName_RDS = new TextBox();
            labelAddress_RDS = new Label();
            textBoxAddress_RDS = new TextBox();
            labelPhone_RDS = new Label();
            textBoxPhone_RDS = new TextBox();
            buttonDone_RDS = new Button();
            buttonCancel_RDS = new Button();
            SuspendLayout();
            labelTicket_RDS.Name = "labelTicket_RDS";
            labelTicket_RDS.Text = "Номер билета";
            labelTicket_RDS.AutoSize = true;
            labelTicket_RDS.Location = new Point(12, 16);
            textBoxTicket_RDS.Name = "textBoxTicket_RDS";
            textBoxTicket_RDS.Location = new Point(128, 12);
            textBoxTicket_RDS.Size = new Size(310, 23);
            textBoxTicket_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelFullName_RDS.Name = "labelFullName_RDS";
            labelFullName_RDS.Text = "ФИО";
            labelFullName_RDS.AutoSize = true;
            labelFullName_RDS.Location = new Point(12, 50);
            textBoxFullName_RDS.Name = "textBoxFullName_RDS";
            textBoxFullName_RDS.Location = new Point(128, 46);
            textBoxFullName_RDS.Size = new Size(310, 23);
            textBoxFullName_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelAddress_RDS.Name = "labelAddress_RDS";
            labelAddress_RDS.Text = "Адрес";
            labelAddress_RDS.AutoSize = true;
            labelAddress_RDS.Location = new Point(12, 84);
            textBoxAddress_RDS.Name = "textBoxAddress_RDS";
            textBoxAddress_RDS.Location = new Point(128, 80);
            textBoxAddress_RDS.Size = new Size(310, 23);
            textBoxAddress_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelPhone_RDS.Name = "labelPhone_RDS";
            labelPhone_RDS.Text = "Телефон";
            labelPhone_RDS.AutoSize = true;
            labelPhone_RDS.Location = new Point(12, 118);
            textBoxPhone_RDS.Name = "textBoxPhone_RDS";
            textBoxPhone_RDS.Location = new Point(128, 114);
            textBoxPhone_RDS.Size = new Size(310, 23);
            textBoxPhone_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonDone_RDS.Name = "buttonDone_RDS";
            buttonDone_RDS.UseVisualStyleBackColor = true;
            buttonDone_RDS.Text = "Сохранить";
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
            Name = "FormReader_RDS";
            Text = "Карточка читателя";
            Controls.AddRange(new Control[] { labelTicket_RDS, textBoxTicket_RDS, labelFullName_RDS, textBoxFullName_RDS, labelAddress_RDS, textBoxAddress_RDS, labelPhone_RDS, textBoxPhone_RDS, buttonDone_RDS, buttonCancel_RDS });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
