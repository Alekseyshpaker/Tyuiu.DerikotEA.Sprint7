using Tyuiu.DerikotEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.DerikotEA.Sprint7.Project.V13
{
    // Окно добавления / изменения страны
    public class FormEditCountry_EA : Form
    {
        private readonly DataService _service;

        private TableLayoutPanel tableLayoutPanelEdit_EA;
        private Label labelName_EA;
        private Label labelCapital_EA;
        private Label labelArea_EA;
        private Label labelPopulation_EA;
        private Label labelNationality_EA;
        private Label labelNote_EA;
        private TextBox textBoxName_EA;
        private TextBox textBoxCapital_EA;
        private NumericUpDown numericUpDownArea_EA;
        private CheckBox checkBoxDeveloped_EA;
        private NumericUpDown numericUpDownPopulation_EA;
        private TextBox textBoxNationality_EA;
        private TextBox textBoxNote_EA;
        private FlowLayoutPanel flowLayoutPanelButtons_EA;
        private Button buttonOk_EA;
        private Button buttonCancel_EA;
        private ToolTip toolTipEdit_EA;

        // Сюда сохраняется результат, если пользователь нажал "Сохранить"
        public Country Result { get; private set; }

        // source == null - значит добавляем новую страну, иначе редактируем переданную
        public FormEditCountry_EA(DataService service, Country source)
        {
            _service = service;
            BuildInterface();

            if (source == null)
            {
                Text = "Добавление страны";
                numericUpDownArea_EA.Value = 1; // площадь не может быть 0
            }
            else
            {
                Text = "Изменение данных страны";
                // Заполняем поля данными выбранной страны
                textBoxName_EA.Text = source.Name;
                textBoxCapital_EA.Text = source.Capital;
                numericUpDownArea_EA.Value = ClampDecimal((decimal)source.Area, numericUpDownArea_EA);
                checkBoxDeveloped_EA.Checked = source.IsDeveloped;
                numericUpDownPopulation_EA.Value = ClampDecimal(source.Population, numericUpDownPopulation_EA);
                textBoxNationality_EA.Text = source.Nationality;
                textBoxNote_EA.Text = source.Note;
            }
        }

        // Ограничиваем значение диапазоном NumericUpDown, чтобы не было ошибки
        private static decimal ClampDecimal(decimal value, NumericUpDown control)
        {
            if (value < control.Minimum)
            {
                return control.Minimum;
            }
            if (value > control.Maximum)
            {
                return control.Maximum;
            }
            return value;
        }

        // Создаём все элементы окна вручную (без дизайнера)
        private void BuildInterface()
        {
            Name = "FormEditCountry_EA";
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(460, 440);
            Size = new Size(520, 480);
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            toolTipEdit_EA = new ToolTip();

            // Таблица: слева подписи, справа поля ввода
            tableLayoutPanelEdit_EA = new TableLayoutPanel();
            tableLayoutPanelEdit_EA.Name = "tableLayoutPanelEdit_EA";
            tableLayoutPanelEdit_EA.Dock = DockStyle.Fill;
            tableLayoutPanelEdit_EA.Padding = new Padding(12);
            tableLayoutPanelEdit_EA.ColumnCount = 2;
            tableLayoutPanelEdit_EA.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLayoutPanelEdit_EA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_EA.RowCount = 7;
            for (int i = 0; i < 5; i++)
            {
                tableLayoutPanelEdit_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            tableLayoutPanelEdit_EA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Подписи к полям
            labelName_EA = CreateLabel("labelName_EA", "Название страны:");
            labelCapital_EA = CreateLabel("labelCapital_EA", "Столица:");
            labelArea_EA = CreateLabel("labelArea_EA", "Площадь, км²:");
            labelPopulation_EA = CreateLabel("labelPopulation_EA", "Население, чел.:");
            labelNationality_EA = CreateLabel("labelNationality_EA", "Преобладающая национальность:");
            labelNote_EA = CreateLabel("labelNote_EA", "Примечание:");
            labelNote_EA.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // Поля ввода
            textBoxName_EA = new TextBox { Name = "textBoxName_EA", Dock = DockStyle.Fill, MaxLength = 100 };
            textBoxCapital_EA = new TextBox { Name = "textBoxCapital_EA", Dock = DockStyle.Fill, MaxLength = 100 };
            numericUpDownArea_EA = new NumericUpDown
            {
                Name = "numericUpDownArea_EA",
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 20000000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };
            checkBoxDeveloped_EA = new CheckBox
            {
                Name = "checkBoxDeveloped_EA",
                Text = "Экономически развитая страна",
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };
            numericUpDownPopulation_EA = new NumericUpDown
            {
                Name = "numericUpDownPopulation_EA",
                Dock = DockStyle.Fill,
                DecimalPlaces = 0,
                Minimum = 0,
                Maximum = 3000000000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };
            textBoxNationality_EA = new TextBox { Name = "textBoxNationality_EA", Dock = DockStyle.Fill, MaxLength = 100 };
            textBoxNote_EA = new TextBox
            {
                Name = "textBoxNote_EA",
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 500
            };

            // Раскладываем подписи и поля по строкам таблицы
            AddRow(0, labelName_EA, textBoxName_EA);
            AddRow(1, labelCapital_EA, textBoxCapital_EA);
            AddRow(2, labelArea_EA, numericUpDownArea_EA);
            AddRow(3, labelPopulation_EA, numericUpDownPopulation_EA);
            tableLayoutPanelEdit_EA.Controls.Add(checkBoxDeveloped_EA, 1, 4);
            AddRow(5, labelNationality_EA, textBoxNationality_EA);
            AddRow(6, labelNote_EA, textBoxNote_EA);

            // Перестраиваем строки: поле примечания растягивается, кнопки идут в самый низ
            tableLayoutPanelEdit_EA.RowCount = 8;
            tableLayoutPanelEdit_EA.RowStyles.Clear();
            for (int i = 0; i < 6; i++)
            {
                tableLayoutPanelEdit_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            tableLayoutPanelEdit_EA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelEdit_EA.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Панель с кнопками (прижаты к правому краю)
            flowLayoutPanelButtons_EA = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelButtons_EA",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true
            };
            // Кнопка "Отмена" просто закрывает окно
            buttonCancel_EA = new Button
            {
                Name = "buttonCancel_EA",
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Size = new Size(96, 30)
            };
            // Кнопка "Сохранить" сначала проверяет данные
            buttonOk_EA = new Button
            {
                Name = "buttonOk_EA",
                Text = "Сохранить",
                Size = new Size(110, 30)
            };
            buttonOk_EA.Click += buttonOk_EA_Click;
            flowLayoutPanelButtons_EA.Controls.Add(buttonCancel_EA);
            flowLayoutPanelButtons_EA.Controls.Add(buttonOk_EA);
            tableLayoutPanelEdit_EA.Controls.Add(flowLayoutPanelButtons_EA, 0, 7);
            tableLayoutPanelEdit_EA.SetColumnSpan(flowLayoutPanelButtons_EA, 2);

            // Enter - сохранить, Esc - отмена
            AcceptButton = buttonOk_EA;
            CancelButton = buttonCancel_EA;

            // Подсказки при наведении мыши
            toolTipEdit_EA.SetToolTip(textBoxName_EA, "Название страны (обязательное поле)");
            toolTipEdit_EA.SetToolTip(textBoxCapital_EA, "Столица (обязательное поле)");
            toolTipEdit_EA.SetToolTip(numericUpDownArea_EA, "Площадь территории в квадратных километрах, больше нуля");
            toolTipEdit_EA.SetToolTip(numericUpDownPopulation_EA, "Количество населения, человек");
            toolTipEdit_EA.SetToolTip(buttonOk_EA, "Проверить введённые данные и сохранить");
            toolTipEdit_EA.SetToolTip(buttonCancel_EA, "Закрыть окно без сохранения");

            Controls.Add(tableLayoutPanelEdit_EA);
        }

        // Быстрое создание подписи с нужным именем
        private Label CreateLabel(string name, string text)
        {
            return new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 8, 12, 8)
            };
        }

        // Добавляет подпись и поле в одну строку таблицы
        private void AddRow(int row, Control label, Control input)
        {
            tableLayoutPanelEdit_EA.Controls.Add(label, 0, row);
            tableLayoutPanelEdit_EA.Controls.Add(input, 1, row);
        }

        // Нажатие на "Сохранить"
        private void buttonOk_EA_Click(object sender, EventArgs e)
        {
            // Собираем страну из значений полей
            Country country = new Country
            {
                Name = textBoxName_EA.Text.Trim(),
                Capital = textBoxCapital_EA.Text.Trim(),
                Area = (double)numericUpDownArea_EA.Value,
                IsDeveloped = checkBoxDeveloped_EA.Checked,
                Population = (long)numericUpDownPopulation_EA.Value,
                Nationality = textBoxNationality_EA.Text.Trim(),
                Note = textBoxNote_EA.Text.Trim()
            };

            // Проверяем данные перед сохранением
            string error = _service.Validate(country);
            if (error != null)
            {
                MessageBox.Show(error, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result = country;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
