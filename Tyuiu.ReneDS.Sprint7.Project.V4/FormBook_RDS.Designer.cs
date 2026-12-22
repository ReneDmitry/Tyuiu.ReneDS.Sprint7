#nullable enable

namespace Tyuiu.ReneDS.Sprint7.Project.V4
{
    partial class FormBook_RDS
    {
        private System.ComponentModel.IContainer? components;
        private Label labelTitle_RDS = null!;
        private TextBox textBoxTitle_RDS = null!;
        private Label labelAuthor_RDS = null!;
        private TextBox textBoxAuthor_RDS = null!;
        private Label labelYear_RDS = null!;
        private TextBox textBoxYear_RDS = null!;
        private Label labelPrice_RDS = null!;
        private TextBox textBoxPrice_RDS = null!;
        private CheckBox checkBoxNewEdition_RDS = null!;
        private Label labelAnnotation_RDS = null!;
        private TextBox textBoxAnnotation_RDS = null!;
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
            labelTitle_RDS = new Label();
            textBoxTitle_RDS = new TextBox();
            labelAuthor_RDS = new Label();
            textBoxAuthor_RDS = new TextBox();
            labelYear_RDS = new Label();
            textBoxYear_RDS = new TextBox();
            labelPrice_RDS = new Label();
            textBoxPrice_RDS = new TextBox();
            checkBoxNewEdition_RDS = new CheckBox();
            labelAnnotation_RDS = new Label();
            textBoxAnnotation_RDS = new TextBox();
            buttonDone_RDS = new Button();
            buttonCancel_RDS = new Button();
            SuspendLayout();
            labelTitle_RDS.Name = "labelTitle_RDS";
            labelTitle_RDS.Text = "Название";
            labelTitle_RDS.AutoSize = true;
            labelTitle_RDS.Location = new Point(12, 16);
            textBoxTitle_RDS.Name = "textBoxTitle_RDS";
            textBoxTitle_RDS.Location = new Point(128, 12);
            textBoxTitle_RDS.Size = new Size(310, 23);
            textBoxTitle_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelAuthor_RDS.Name = "labelAuthor_RDS";
            labelAuthor_RDS.Text = "Автор";
            labelAuthor_RDS.AutoSize = true;
            labelAuthor_RDS.Location = new Point(12, 50);
            textBoxAuthor_RDS.Name = "textBoxAuthor_RDS";
            textBoxAuthor_RDS.Location = new Point(128, 46);
            textBoxAuthor_RDS.Size = new Size(310, 23);
            textBoxAuthor_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelYear_RDS.Name = "labelYear_RDS";
            labelYear_RDS.Text = "Год издания";
            labelYear_RDS.AutoSize = true;
            labelYear_RDS.Location = new Point(12, 84);
            textBoxYear_RDS.Name = "textBoxYear_RDS";
            textBoxYear_RDS.Location = new Point(128, 80);
            textBoxYear_RDS.Size = new Size(310, 23);
            textBoxYear_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelPrice_RDS.Name = "labelPrice_RDS";
            labelPrice_RDS.Text = "Цена, руб.";
            labelPrice_RDS.AutoSize = true;
            labelPrice_RDS.Location = new Point(12, 118);
            textBoxPrice_RDS.Name = "textBoxPrice_RDS";
            textBoxPrice_RDS.Location = new Point(128, 114);
            textBoxPrice_RDS.Size = new Size(310, 23);
            textBoxPrice_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            checkBoxNewEdition_RDS.Name = "checkBoxNewEdition_RDS";
            checkBoxNewEdition_RDS.Text = "Новое издание";
            checkBoxNewEdition_RDS.AutoSize = true;
            checkBoxNewEdition_RDS.Location = new Point(128, 148);
            labelAnnotation_RDS.Name = "labelAnnotation_RDS";
            labelAnnotation_RDS.Text = "Аннотация";
            labelAnnotation_RDS.AutoSize = true;
            labelAnnotation_RDS.Location = new Point(12, 186);
            textBoxAnnotation_RDS.Name = "textBoxAnnotation_RDS";
            textBoxAnnotation_RDS.Location = new Point(128, 182);
            textBoxAnnotation_RDS.Size = new Size(310, 65);
            textBoxAnnotation_RDS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxAnnotation_RDS.Multiline = true;
            textBoxAnnotation_RDS.ScrollBars = ScrollBars.Vertical;
            buttonDone_RDS.Name = "buttonDone_RDS";
            buttonDone_RDS.UseVisualStyleBackColor = true;
            buttonDone_RDS.Text = "Сохранить";
            buttonDone_RDS.Size = new Size(100, 29);
            buttonDone_RDS.Click += Done_Click;
            buttonCancel_RDS.Name = "buttonCancel_RDS";
            buttonCancel_RDS.UseVisualStyleBackColor = true;
            buttonCancel_RDS.Text = "Отмена";
            buttonCancel_RDS.Size = new Size(90, 29);
            buttonDone_RDS.Location = new Point(238, 263);
            buttonCancel_RDS.Location = new Point(348, 263);
            buttonDone_RDS.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel_RDS.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel_RDS.DialogResult = DialogResult.Cancel;
            AcceptButton = buttonDone_RDS;
            CancelButton = buttonCancel_RDS;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 304);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "FormBook_RDS";
            Text = "Карточка книги";
            Controls.AddRange(new Control[] { labelTitle_RDS, textBoxTitle_RDS, labelAuthor_RDS, textBoxAuthor_RDS, labelYear_RDS, textBoxYear_RDS, labelPrice_RDS, textBoxPrice_RDS, checkBoxNewEdition_RDS, labelAnnotation_RDS, textBoxAnnotation_RDS, buttonDone_RDS, buttonCancel_RDS });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
