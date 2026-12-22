namespace Tyuiu.DerikotEA.Sprint7.Project.V13
{
    // Окно "О программе"
    public class FormAbout_EA : Form
    {
        private TableLayoutPanel tableLayoutPanelAbout_EA;
        private Label labelTitle_EA;
        private Label labelDescription_EA;
        private Label labelAuthor_EA;
        private Label labelVersion_EA;
        private Button buttonOk_EA;

        public FormAbout_EA()
        {
            // Настройки самого окна
            Name = "FormAbout_EA";
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "О программе";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 230);

            // Таблица для ровного расположения текста и кнопки
            tableLayoutPanelAbout_EA = new TableLayoutPanel
            {
                Name = "tableLayoutPanelAbout_EA",
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 1,
                RowCount = 5
            };
            tableLayoutPanelAbout_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelAbout_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelAbout_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutPanelAbout_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            // Последняя строка растягивается, чтобы кнопка ушла вниз
            tableLayoutPanelAbout_EA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Заголовок
            labelTitle_EA = new Label
            {
                Name = "labelTitle_EA",
                Text = "Справочник стран мира",
                AutoSize = true,
                Font = new Font(Font.FontFamily, 14F, FontStyle.Bold),
                Margin = new Padding(3, 3, 3, 10)
            };
            // Краткое описание программы
            labelDescription_EA = new Label
            {
                Name = "labelDescription_EA",
                Text = "Учебное приложение Windows Forms. Предметная область: география. " +
                       "Данные хранятся в CSV-файле.",
                AutoSize = true,
                MaximumSize = new Size(400, 0),
                Margin = new Padding(3, 3, 3, 10)
            };
            // Данные автора
            labelAuthor_EA = new Label
            {
                Name = "labelAuthor_EA",
                Text = "Автор: Derikot E.A.\nГруппа: ИБКСб-26-1\nСпринт 7, вариант 13",
                AutoSize = true,
                Margin = new Padding(3, 3, 3, 10)
            };
            // Версия программы
            labelVersion_EA = new Label
            {
                Name = "labelVersion_EA",
                Text = "Версия 1.0",
                AutoSize = true
            };
            // Кнопка закрытия окна
            buttonOk_EA = new Button
            {
                Name = "buttonOk_EA",
                Text = "OK",
                DialogResult = DialogResult.OK,
                Size = new Size(90, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            // Добавляем все элементы в таблицу по строкам
            tableLayoutPanelAbout_EA.Controls.Add(labelTitle_EA, 0, 0);
            tableLayoutPanelAbout_EA.Controls.Add(labelDescription_EA, 0, 1);
            tableLayoutPanelAbout_EA.Controls.Add(labelAuthor_EA, 0, 2);
            tableLayoutPanelAbout_EA.Controls.Add(labelVersion_EA, 0, 3);
            tableLayoutPanelAbout_EA.Controls.Add(buttonOk_EA, 0, 4);

            Controls.Add(tableLayoutPanelAbout_EA);
            // Enter и Esc закрывают окно
            AcceptButton = buttonOk_EA;
            CancelButton = buttonOk_EA;
        }
    }
}
