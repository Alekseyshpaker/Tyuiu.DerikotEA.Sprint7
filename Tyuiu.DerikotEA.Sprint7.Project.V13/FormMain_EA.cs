using Tyuiu.DerikotEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.DerikotEA.Sprint7.Project.V13
{
    // Главное окно программы "Справочник стран мира"
    public class FormMain_EA : Form
    {
        private readonly DataService _service = new DataService();
        private List<Country> _countries = new List<Country>(); // все страны из файла
        private List<Country> _view = new List<Country>();      // то, что сейчас показано в таблице (после поиска/фильтров/сортировки)
        private string _currentPath;      // путь к текущему CSV-файлу
        private bool _isModified;         // были ли изменения с момента сохранения
        private bool _isUpdating;         // флаг, чтобы события элементов не срабатывали, пока мы сами меняем их значения
        private CountrySortField _sortField = CountrySortField.Name; // текущее поле сортировки
        private bool _sortAscending = true;                          // направление сортировки

        // Элементы меню
        private MenuStrip menuStripMain_EA;
        private ToolStripMenuItem toolStripMenuItemFile_EA;
        private ToolStripMenuItem toolStripMenuItemOpen_EA;
        private ToolStripMenuItem toolStripMenuItemSave_EA;
        private ToolStripMenuItem toolStripMenuItemSaveAs_EA;
        private ToolStripMenuItem toolStripMenuItemExit_EA;
        private ToolStripMenuItem toolStripMenuItemData_EA;
        private ToolStripMenuItem toolStripMenuItemAdd_EA;
        private ToolStripMenuItem toolStripMenuItemEdit_EA;
        private ToolStripMenuItem toolStripMenuItemDelete_EA;
        private ToolStripMenuItem toolStripMenuItemHelp_EA;
        private ToolStripMenuItem toolStripMenuItemGuide_EA;
        private ToolStripMenuItem toolStripMenuItemAbout_EA;

        // Панель инструментов (кнопки под меню)
        private ToolStrip toolStripMain_EA;
        private ToolStripButton toolStripButtonOpen_EA;
        private ToolStripButton toolStripButtonSave_EA;
        private ToolStripButton toolStripButtonAdd_EA;
        private ToolStripButton toolStripButtonEdit_EA;
        private ToolStripButton toolStripButtonDelete_EA;
        private ToolStripButton toolStripButtonGuide_EA;

        // Панель фильтров и сортировки над таблицей
        private FlowLayoutPanel flowLayoutPanelFilter_EA;
        private Label labelSearch_EA;
        private TextBox textBoxSearch_EA;
        private Label labelFilterDeveloped_EA;
        private ComboBox comboBoxFilterDeveloped_EA;
        private Label labelMinPopulation_EA;
        private NumericUpDown numericUpDownMinPopulation_EA;
        private Label labelSortField_EA;
        private ComboBox comboBoxSortField_EA;
        private ComboBox comboBoxSortOrder_EA;
        private Button buttonResetFilter_EA;

        // Левая часть - таблица стран, правая - статистика и гистограмма
        private SplitContainer splitContainerMain_EA;
        private DataGridView dataGridViewCountries_EA;
        private TableLayoutPanel tableLayoutPanelRight_EA;
        private GroupBox groupBoxStatistics_EA;
        private DataGridView dataGridViewStatistics_EA;
        private GroupBox groupBoxChart_EA;
        private FlowLayoutPanel flowLayoutPanelChart_EA;
        private Label labelChartField_EA;
        private ComboBox comboBoxChartField_EA;
        private Label labelChartBins_EA;
        private NumericUpDown numericUpDownChartBins_EA;
        private HistogramPanel_EA panelHistogram_EA;

        // Строка состояния внизу окна и всплывающие подсказки
        private StatusStrip statusStripMain_EA;
        private ToolStripStatusLabel toolStripStatusLabelCount_EA;
        private ToolStripStatusLabel toolStripStatusLabelFile_EA;
        private ToolTip toolTipMain_EA;

        public FormMain_EA()
        {
            // Основные параметры главного окна
            Name = "FormMain_EA";
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Справочник стран мира";
            MinimumSize = new Size(980, 600);
            Size = new Size(1240, 740);
            StartPosition = FormStartPosition.CenterScreen;

            toolTipMain_EA = new ToolTip();
            toolTipMain_EA.ShowAlways = true;

            // Пока строим интерфейс, события изменения значений нам не нужны
            _isUpdating = true;
            BuildMenu();
            BuildToolStrip();
            BuildFilterPanel();
            BuildContent();
            BuildStatusStrip();

            // Добавляем все основные блоки на форму
            Controls.Add(splitContainerMain_EA);
            Controls.Add(flowLayoutPanelFilter_EA);
            Controls.Add(toolStripMain_EA);
            Controls.Add(menuStripMain_EA);
            Controls.Add(statusStripMain_EA);
            MainMenuStrip = menuStripMain_EA;
            _isUpdating = false;

            // Подписываемся на загрузку формы и попытку закрытия
            Load += FormMain_EA_Load;
            FormClosing += FormMain_EA_FormClosing;
        }

        // Создаём верхнее меню
        private void BuildMenu()
        {
            menuStripMain_EA = new MenuStrip { Name = "menuStripMain_EA" };

            // Пункты меню "Файл"
            toolStripMenuItemOpen_EA = new ToolStripMenuItem("Открыть...", null, OpenData_Click) { Name = "toolStripMenuItemOpen_EA", ShortcutKeys = Keys.Control | Keys.O };
            toolStripMenuItemSave_EA = new ToolStripMenuItem("Сохранить", null, SaveData_Click) { Name = "toolStripMenuItemSave_EA", ShortcutKeys = Keys.Control | Keys.S };
            toolStripMenuItemSaveAs_EA = new ToolStripMenuItem("Сохранить как...", null, SaveDataAs_Click) { Name = "toolStripMenuItemSaveAs_EA" };
            toolStripMenuItemExit_EA = new ToolStripMenuItem("Выход", null, Exit_Click) { Name = "toolStripMenuItemExit_EA" };
            toolStripMenuItemFile_EA = new ToolStripMenuItem("Файл") { Name = "toolStripMenuItemFile_EA" };
            toolStripMenuItemFile_EA.DropDownItems.Add(toolStripMenuItemOpen_EA);
            toolStripMenuItemFile_EA.DropDownItems.Add(toolStripMenuItemSave_EA);
            toolStripMenuItemFile_EA.DropDownItems.Add(toolStripMenuItemSaveAs_EA);
            toolStripMenuItemFile_EA.DropDownItems.Add(new ToolStripSeparator { Name = "toolStripSeparatorMenuFile_EA" });
            toolStripMenuItemFile_EA.DropDownItems.Add(toolStripMenuItemExit_EA);

            // Пункты меню "Данные"
            toolStripMenuItemAdd_EA = new ToolStripMenuItem("Добавить страну...", null, AddCountry_Click) { Name = "toolStripMenuItemAdd_EA", ShortcutKeys = Keys.Control | Keys.N };
            toolStripMenuItemEdit_EA = new ToolStripMenuItem("Изменить...", null, EditCountry_Click) { Name = "toolStripMenuItemEdit_EA", ShortcutKeys = Keys.Control | Keys.E };
            toolStripMenuItemDelete_EA = new ToolStripMenuItem("Удалить", null, DeleteCountry_Click) { Name = "toolStripMenuItemDelete_EA", ShortcutKeyDisplayString = "Del" };
            toolStripMenuItemData_EA = new ToolStripMenuItem("Данные") { Name = "toolStripMenuItemData_EA" };
            toolStripMenuItemData_EA.DropDownItems.Add(toolStripMenuItemAdd_EA);
            toolStripMenuItemData_EA.DropDownItems.Add(toolStripMenuItemEdit_EA);
            toolStripMenuItemData_EA.DropDownItems.Add(toolStripMenuItemDelete_EA);

            // Пункты меню "Справка"
            toolStripMenuItemGuide_EA = new ToolStripMenuItem("Руководство пользователя", null, Guide_Click) { Name = "toolStripMenuItemGuide_EA", ShortcutKeys = Keys.F1 };
            toolStripMenuItemAbout_EA = new ToolStripMenuItem("О программе", null, About_Click) { Name = "toolStripMenuItemAbout_EA" };
            toolStripMenuItemHelp_EA = new ToolStripMenuItem("Справка") { Name = "toolStripMenuItemHelp_EA" };
            toolStripMenuItemHelp_EA.DropDownItems.Add(toolStripMenuItemGuide_EA);
            toolStripMenuItemHelp_EA.DropDownItems.Add(toolStripMenuItemAbout_EA);

            // Добавляем главные пункты в строку меню
            menuStripMain_EA.Items.Add(toolStripMenuItemFile_EA);
            menuStripMain_EA.Items.Add(toolStripMenuItemData_EA);
            menuStripMain_EA.Items.Add(toolStripMenuItemHelp_EA);
        }

        // Создаём панель инструментов с кнопками
        private void BuildToolStrip()
        {
            toolStripMain_EA = new ToolStrip { Name = "toolStripMain_EA", GripStyle = ToolStripGripStyle.Hidden, ShowItemToolTips = true };

            toolStripButtonOpen_EA = CreateToolButton("toolStripButtonOpen_EA", "Открыть", "Открыть CSV-файл с данными (Ctrl+O)", OpenData_Click);
            toolStripButtonSave_EA = CreateToolButton("toolStripButtonSave_EA", "Сохранить", "Сохранить данные в файл (Ctrl+S)", SaveData_Click);
            toolStripButtonAdd_EA = CreateToolButton("toolStripButtonAdd_EA", "Добавить", "Добавить новую страну (Ctrl+N)", AddCountry_Click);
            toolStripButtonEdit_EA = CreateToolButton("toolStripButtonEdit_EA", "Изменить", "Изменить выбранную страну (Ctrl+E)", EditCountry_Click);
            toolStripButtonDelete_EA = CreateToolButton("toolStripButtonDelete_EA", "Удалить", "Удалить выбранную страну (Delete)", DeleteCountry_Click);
            toolStripButtonGuide_EA = CreateToolButton("toolStripButtonGuide_EA", "Справка", "Руководство пользователя (F1)", Guide_Click);

            toolStripMain_EA.Items.Add(toolStripButtonOpen_EA);
            toolStripMain_EA.Items.Add(toolStripButtonSave_EA);
            toolStripMain_EA.Items.Add(new ToolStripSeparator { Name = "toolStripSeparatorFile_EA" });
            toolStripMain_EA.Items.Add(toolStripButtonAdd_EA);
            toolStripMain_EA.Items.Add(toolStripButtonEdit_EA);
            toolStripMain_EA.Items.Add(toolStripButtonDelete_EA);
            toolStripMain_EA.Items.Add(new ToolStripSeparator { Name = "toolStripSeparatorHelp_EA" });
            toolStripMain_EA.Items.Add(toolStripButtonGuide_EA);
        }

        // Небольшой помощник, чтобы не писать одно и то же для каждой кнопки тулбара
        private ToolStripButton CreateToolButton(string name, string text, string tip, EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton(text);
            button.Name = name;
            button.ToolTipText = tip;
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += handler;
            return button;
        }

        // Панель с поиском, фильтрами и сортировкой
        private void BuildFilterPanel()
        {
            flowLayoutPanelFilter_EA = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelFilter_EA",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(8, 6, 8, 6)
            };

            // Поиск
            labelSearch_EA = CreateFilterLabel("labelSearch_EA", "Поиск:");
            textBoxSearch_EA = new TextBox { Name = "textBoxSearch_EA", Width = 200, Margin = new Padding(3, 3, 14, 3) };
            textBoxSearch_EA.TextChanged += FilterChanged;

            // Фильтр по развитости
            labelFilterDeveloped_EA = CreateFilterLabel("labelFilterDeveloped_EA", "Развитость:");
            comboBoxFilterDeveloped_EA = new ComboBox { Name = "comboBoxFilterDeveloped_EA", DropDownStyle = ComboBoxStyle.DropDownList, Width = 140, Margin = new Padding(3, 3, 14, 3) };
            comboBoxFilterDeveloped_EA.Items.AddRange(new object[] { "Все страны", "Развитые", "Развивающиеся" });
            comboBoxFilterDeveloped_EA.SelectedIndex = 0;
            comboBoxFilterDeveloped_EA.SelectedIndexChanged += FilterChanged;

            // Фильтр по минимальному населению (в миллионах)
            labelMinPopulation_EA = CreateFilterLabel("labelMinPopulation_EA", "Население от, млн:");
            numericUpDownMinPopulation_EA = new NumericUpDown
            {
                Name = "numericUpDownMinPopulation_EA",
                Width = 80,
                Minimum = 0,
                Maximum = 3000,
                DecimalPlaces = 0,
                Margin = new Padding(3, 3, 14, 3)
            };
            numericUpDownMinPopulation_EA.ValueChanged += FilterChanged;

            // Сортировка: поле и направление
            labelSortField_EA = CreateFilterLabel("labelSortField_EA", "Сортировка:");
            comboBoxSortField_EA = new ComboBox { Name = "comboBoxSortField_EA", DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Margin = new Padding(3, 3, 3, 3) };
            comboBoxSortField_EA.Items.AddRange(new object[] { "Название", "Столица", "Площадь", "Население", "Национальность" });
            comboBoxSortField_EA.SelectedIndex = 0;
            comboBoxSortField_EA.SelectedIndexChanged += SortChanged;

            comboBoxSortOrder_EA = new ComboBox { Name = "comboBoxSortOrder_EA", DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Margin = new Padding(3, 3, 14, 3) };
            comboBoxSortOrder_EA.Items.AddRange(new object[] { "по возрастанию", "по убыванию" });
            comboBoxSortOrder_EA.SelectedIndex = 0;
            comboBoxSortOrder_EA.SelectedIndexChanged += SortChanged;

            // Кнопка сброса всех фильтров
            buttonResetFilter_EA = new Button { Name = "buttonResetFilter_EA", Text = "Сбросить", Size = new Size(90, 26), Margin = new Padding(3, 2, 3, 2) };
            buttonResetFilter_EA.Click += ResetFilter_Click;

            // Раскладываем элементы на панели слева направо
            flowLayoutPanelFilter_EA.Controls.Add(labelSearch_EA);
            flowLayoutPanelFilter_EA.Controls.Add(textBoxSearch_EA);
            flowLayoutPanelFilter_EA.Controls.Add(labelFilterDeveloped_EA);
            flowLayoutPanelFilter_EA.Controls.Add(comboBoxFilterDeveloped_EA);
            flowLayoutPanelFilter_EA.Controls.Add(labelMinPopulation_EA);
            flowLayoutPanelFilter_EA.Controls.Add(numericUpDownMinPopulation_EA);
            flowLayoutPanelFilter_EA.Controls.Add(labelSortField_EA);
            flowLayoutPanelFilter_EA.Controls.Add(comboBoxSortField_EA);
            flowLayoutPanelFilter_EA.Controls.Add(comboBoxSortOrder_EA);
            flowLayoutPanelFilter_EA.Controls.Add(buttonResetFilter_EA);

            // Подсказки при наведении
            toolTipMain_EA.SetToolTip(textBoxSearch_EA, "Поиск по названию, столице, национальности и примечанию");
            toolTipMain_EA.SetToolTip(comboBoxFilterDeveloped_EA, "Показать все, только развитые или только развивающиеся страны");
            toolTipMain_EA.SetToolTip(numericUpDownMinPopulation_EA, "Показывать страны с населением не меньше указанного (в миллионах человек)");
            toolTipMain_EA.SetToolTip(comboBoxSortField_EA, "Столбец, по которому сортируется таблица");
            toolTipMain_EA.SetToolTip(comboBoxSortOrder_EA, "Направление сортировки");
            toolTipMain_EA.SetToolTip(buttonResetFilter_EA, "Очистить поиск и фильтры, вернуть сортировку по названию");
        }

        // Создаёт подпись для панели фильтров
        private Label CreateFilterLabel(string name, string text)
        {
            return new Label
            {
                Name = name,
                Text = text,
                AutoSize = true,
                Margin = new Padding(3, 7, 3, 3)
            };
        }

        // Основное содержимое окна: таблица стран, статистика и гистограмма
        private void BuildContent()
        {
            // Таблица со странами
            dataGridViewCountries_EA = new DataGridView
            {
                Name = "dataGridViewCountries_EA",
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            // Чередование цвета строк, чтобы таблица читалась легче
            dataGridViewCountries_EA.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);
            dataGridViewCountries_EA.Columns.Add(CreateTextColumn("columnName_EA", "Название", "Name", 16, DataGridViewContentAlignment.MiddleLeft, null));
            dataGridViewCountries_EA.Columns.Add(CreateTextColumn("columnCapital_EA", "Столица", "Capital", 14, DataGridViewContentAlignment.MiddleLeft, null));
            dataGridViewCountries_EA.Columns.Add(CreateTextColumn("columnArea_EA", "Площадь, км²", "Area", 14, DataGridViewContentAlignment.MiddleRight, "N0"));
            // Столбец с галочкой "развитая страна"
            DataGridViewCheckBoxColumn columnDeveloped = new DataGridViewCheckBoxColumn
            {
                Name = "columnDeveloped_EA",
                HeaderText = "Развитая",
                DataPropertyName = "IsDeveloped",
                FillWeight = 9,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            dataGridViewCountries_EA.Columns.Add(columnDeveloped);
            dataGridViewCountries_EA.Columns.Add(CreateTextColumn("columnPopulation_EA", "Население", "Population", 14, DataGridViewContentAlignment.MiddleRight, "N0"));
            dataGridViewCountries_EA.Columns.Add(CreateTextColumn("columnNationality_EA", "Национальность", "Nationality", 16, DataGridViewContentAlignment.MiddleLeft, null));
            DataGridViewTextBoxColumn columnNote = CreateTextColumn("columnNote_EA", "Примечание", "Note", 22, DataGridViewContentAlignment.MiddleLeft, null);
            columnNote.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewCountries_EA.Columns.Add(columnNote);
            // События таблицы: сортировка по клику на заголовок, редактирование по двойному клику, удаление по Delete
            dataGridViewCountries_EA.ColumnHeaderMouseClick += dataGridViewCountries_EA_ColumnHeaderMouseClick;
            dataGridViewCountries_EA.CellDoubleClick += dataGridViewCountries_EA_CellDoubleClick;
            dataGridViewCountries_EA.KeyDown += dataGridViewCountries_EA_KeyDown;

            // Таблица статистики
            dataGridViewStatistics_EA = new DataGridView
            {
                Name = "dataGridViewStatistics_EA",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dataGridViewStatistics_EA.Columns.Add("columnStatName_EA", "Показатель");
            dataGridViewStatistics_EA.Columns.Add("columnStatArea_EA", "Площадь, км²");
            dataGridViewStatistics_EA.Columns.Add("columnStatPopulation_EA", "Население, чел.");
            dataGridViewStatistics_EA.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewStatistics_EA.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewStatistics_EA.Columns[0].FillWeight = 26;
            foreach (DataGridViewColumn column in dataGridViewStatistics_EA.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Группа "Статистика"
            groupBoxStatistics_EA = new GroupBox
            {
                Name = "groupBoxStatistics_EA",
                Text = "Статистика по отображаемым данным",
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 4, 8, 8)
            };
            groupBoxStatistics_EA.Controls.Add(dataGridViewStatistics_EA);

            // Настройки гистограммы: показатель и число интервалов
            labelChartField_EA = CreateFilterLabel("labelChartField_EA", "Показатель:");
            comboBoxChartField_EA = new ComboBox { Name = "comboBoxChartField_EA", DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
            comboBoxChartField_EA.Items.AddRange(new object[] { "Площадь", "Население" });
            comboBoxChartField_EA.SelectedIndex = 0;
            comboBoxChartField_EA.SelectedIndexChanged += ChartSettingsChanged;
            labelChartBins_EA = CreateFilterLabel("labelChartBins_EA", "Интервалов:");
            numericUpDownChartBins_EA = new NumericUpDown { Name = "numericUpDownChartBins_EA", Width = 60, Minimum = 3, Maximum = 15, Value = 6 };
            numericUpDownChartBins_EA.ValueChanged += ChartSettingsChanged;

            flowLayoutPanelChart_EA = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelChart_EA",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true
            };
            flowLayoutPanelChart_EA.Controls.Add(labelChartField_EA);
            flowLayoutPanelChart_EA.Controls.Add(comboBoxChartField_EA);
            flowLayoutPanelChart_EA.Controls.Add(labelChartBins_EA);
            flowLayoutPanelChart_EA.Controls.Add(numericUpDownChartBins_EA);

            // Сама панель гистограммы
            panelHistogram_EA = new HistogramPanel_EA { Name = "panelHistogram_EA", Dock = DockStyle.Fill };

            groupBoxChart_EA = new GroupBox
            {
                Name = "groupBoxChart_EA",
                Text = "Гистограмма",
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 4, 8, 8)
            };
            groupBoxChart_EA.Controls.Add(panelHistogram_EA);
            groupBoxChart_EA.Controls.Add(flowLayoutPanelChart_EA);

            // Правая колонка: сверху статистика, снизу гистограмма
            tableLayoutPanelRight_EA = new TableLayoutPanel
            {
                Name = "tableLayoutPanelRight_EA",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tableLayoutPanelRight_EA.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tableLayoutPanelRight_EA.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            tableLayoutPanelRight_EA.Controls.Add(groupBoxStatistics_EA, 0, 0);
            tableLayoutPanelRight_EA.Controls.Add(groupBoxChart_EA, 0, 1);

            // Делитель: слева таблица, справа панель статистики и графика
            splitContainerMain_EA = new SplitContainer
            {
                Name = "splitContainerMain_EA",
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical
            };
            splitContainerMain_EA.Panel1.Controls.Add(dataGridViewCountries_EA);
            splitContainerMain_EA.Panel2.Controls.Add(tableLayoutPanelRight_EA);

            toolTipMain_EA.SetToolTip(dataGridViewCountries_EA, "Список стран. Щелчок по заголовку — сортировка, двойной щелчок по строке — изменение");
            toolTipMain_EA.SetToolTip(comboBoxChartField_EA, "Показатель, по которому строится гистограмма");
            toolTipMain_EA.SetToolTip(numericUpDownChartBins_EA, "Количество интервалов гистограммы");
        }

        // Создаёт текстовый столбец таблицы с нужными настройками
        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header, string property, float weight, DataGridViewContentAlignment alignment, string format)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            column.DefaultCellStyle.Alignment = alignment;
            if (format != null)
            {
                column.DefaultCellStyle.Format = format;
            }
            return column;
        }

        // Строка состояния внизу окна
        private void BuildStatusStrip()
        {
            statusStripMain_EA = new StatusStrip { Name = "statusStripMain_EA" };
            toolStripStatusLabelCount_EA = new ToolStripStatusLabel { Name = "toolStripStatusLabelCount_EA", Text = "Записей: 0" };
            toolStripStatusLabelFile_EA = new ToolStripStatusLabel
            {
                Name = "toolStripStatusLabelFile_EA",
                Text = "Файл не открыт",
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight
            };
            statusStripMain_EA.Items.Add(toolStripStatusLabelCount_EA);
            statusStripMain_EA.Items.Add(toolStripStatusLabelFile_EA);
        }

        // При загрузке окна настраиваем делитель и открываем файл по умолчанию
        private void FormMain_EA_Load(object sender, EventArgs e)
        {
            splitContainerMain_EA.Panel1MinSize = 380;
            splitContainerMain_EA.Panel2MinSize = 380;
            int distance = (int)(splitContainerMain_EA.Width * 0.58);
            distance = Math.Max(splitContainerMain_EA.Panel1MinSize, Math.Min(distance, splitContainerMain_EA.Width - splitContainerMain_EA.Panel2MinSize));
            splitContainerMain_EA.SplitterDistance = distance;

            // Файл countries.csv лежит рядом с exe в папке Data
            string defaultPath = Path.Combine(AppContext.BaseDirectory, "Data", "countries.csv");
            if (File.Exists(defaultPath))
            {
                LoadFile(defaultPath);
            }
            else
            {
                RefreshView();
            }
        }

        // Перед закрытием спрашиваем, сохранить ли изменения
        private void FormMain_EA_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                e.Cancel = true;
            }
        }

        // Загружает страны из файла и обновляет таблицу
        private void LoadFile(string path)
        {
            try
            {
                _countries = _service.LoadFromCsv(path);
                _currentPath = path;
                _isModified = false;
                RefreshView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть файл:\n" + ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Сохраняет страны в файл
        private bool SaveFile(string path)
        {
            try
            {
                _service.SaveToCsv(path, _countries);
                _currentPath = path;
                _isModified = false;
                UpdateStatus();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить файл:\n" + ex.Message, "Ошибка записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Сохранение: saveAs == true - всегда спрашиваем новый путь
        private bool SaveData(bool saveAs)
        {
            string path = _currentPath;
            if (saveAs || string.IsNullOrEmpty(path))
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                    dialog.DefaultExt = "csv";
                    dialog.FileName = string.IsNullOrEmpty(_currentPath) ? "countries.csv" : Path.GetFileName(_currentPath);
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return false;
                    }
                    path = dialog.FileName;
                }
            }
            return SaveFile(path);
        }

        // Если есть несохранённые изменения - спрашиваем "Сохранить изменения?"
        // false возвращаем только если пользователь нажал "Отмена" (значит, действие надо отменить)
        private bool ConfirmSaveChanges()
        {
            if (!_isModified)
            {
                return true;
            }
            DialogResult answer = MessageBox.Show("Данные были изменены. Сохранить изменения?", "Сохранение",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel)
            {
                return false;
            }
            if (answer == DialogResult.Yes)
            {
                return SaveData(false);
            }
            return true;
        }

        // Меню "Файл -> Открыть"
        private void OpenData_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                return;
            }
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadFile(dialog.FileName);
                }
            }
        }

        // Меню "Файл -> Сохранить"
        private void SaveData_Click(object sender, EventArgs e)
        {
            SaveData(false);
        }

        // Меню "Файл -> Сохранить как..."
        private void SaveDataAs_Click(object sender, EventArgs e)
        {
            SaveData(true);
        }

        // Меню "Файл -> Выход"
        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Добавление новой страны
        private void AddCountry_Click(object sender, EventArgs e)
        {
            using (FormEditCountry_EA dialog = new FormEditCountry_EA(_service, null))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _countries.Add(dialog.Result);
                    _isModified = true;
                    ResetFilterControls();
                    RefreshView(dialog.Result);
                }
            }
        }

        // Изменение выбранной страны
        private void EditCountry_Click(object sender, EventArgs e)
        {
            Country selected = GetSelectedCountry();
            if (selected == null)
            {
                MessageBox.Show("Выберите страну в таблице.", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (FormEditCountry_EA dialog = new FormEditCountry_EA(_service, selected))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    selected.CopyFrom(dialog.Result);
                    _isModified = true;
                    RefreshView(selected);
                }
            }
        }

        // Удаление выбранной страны (с подтверждением)
        private void DeleteCountry_Click(object sender, EventArgs e)
        {
            Country selected = GetSelectedCountry();
            if (selected == null)
            {
                MessageBox.Show("Выберите страну в таблице.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult answer = MessageBox.Show("Удалить страну «" + selected.Name + "»?", "Удаление",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                _countries.Remove(selected);
                _isModified = true;
                RefreshView();
            }
        }

        // Открытие руководства пользователя
        private void Guide_Click(object sender, EventArgs e)
        {
            using (FormGuide_EA guide = new FormGuide_EA())
            {
                guide.ShowDialog(this);
            }
        }

        // Открытие окна "О программе"
        private void About_Click(object sender, EventArgs e)
        {
            using (FormAbout_EA about = new FormAbout_EA())
            {
                about.ShowDialog(this);
            }
        }

        // Изменился поиск или фильтр - пересчитываем таблицу
        private void FilterChanged(object sender, EventArgs e)
        {
            if (!_isUpdating)
            {
                RefreshView();
            }
        }

        // Изменилась сортировка (поле или направление)
        private void SortChanged(object sender, EventArgs e)
        {
            if (_isUpdating)
            {
                return;
            }
            _sortField = (CountrySortField)comboBoxSortField_EA.SelectedIndex;
            _sortAscending = comboBoxSortOrder_EA.SelectedIndex == 0;
            RefreshView();
        }

        // Изменились настройки гистограммы
        private void ChartSettingsChanged(object sender, EventArgs e)
        {
            if (!_isUpdating)
            {
                UpdateHistogram();
            }
        }

        // Кнопка "Сбросить" - возвращаем поиск, фильтры и сортировку в исходное состояние
        private void ResetFilter_Click(object sender, EventArgs e)
        {
            ResetFilterControls();
            _sortField = CountrySortField.Name;
            _sortAscending = true;
            _isUpdating = true;
            comboBoxSortField_EA.SelectedIndex = 0;
            comboBoxSortOrder_EA.SelectedIndex = 0;
            _isUpdating = false;
            RefreshView();
        }

        // Очищаем только поиск и фильтры (сортировку не трогаем)
        private void ResetFilterControls()
        {
            _isUpdating = true;
            textBoxSearch_EA.Text = "";
            comboBoxFilterDeveloped_EA.SelectedIndex = 0;
            numericUpDownMinPopulation_EA.Value = 0;
            _isUpdating = false;
        }

        // Клик по заголовку столбца таблицы - сортируем по этому полю
        private void dataGridViewCountries_EA_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string property = dataGridViewCountries_EA.Columns[e.ColumnIndex].DataPropertyName;
            CountrySortField field;
            // По названию свойства из столбца определяем поле сортировки
            switch (property)
            {
                case "Name":
                    field = CountrySortField.Name;
                    break;
                case "Capital":
                    field = CountrySortField.Capital;
                    break;
                case "Area":
                    field = CountrySortField.Area;
                    break;
                case "Population":
                    field = CountrySortField.Population;
                    break;
                case "Nationality":
                    field = CountrySortField.Nationality;
                    break;
                default:
                    return; // этот столбец не сортируем (например, "Примечание")
            }

            // Повторный клик по тому же столбцу меняет направление сортировки
            if (field == _sortField)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortField = field;
                _sortAscending = true;
            }

            // Синхронизируем выпадающие списки сортировки с новым состоянием
            _isUpdating = true;
            comboBoxSortField_EA.SelectedIndex = (int)_sortField;
            comboBoxSortOrder_EA.SelectedIndex = _sortAscending ? 0 : 1;
            _isUpdating = false;
            RefreshView();
        }

        // Двойной клик по строке - открываем редактирование
        private void dataGridViewCountries_EA_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditCountry_Click(sender, e);
            }
        }

        // Клавиша Delete на таблице - удаление страны
        private void dataGridViewCountries_EA_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DeleteCountry_Click(sender, e);
                e.Handled = true;
            }
        }

        // Возвращает страну из выделенной строки таблицы (или null, если ничего не выбрано)
        private Country GetSelectedCountry()
        {
            if (dataGridViewCountries_EA.CurrentRow == null)
            {
                return null;
            }
            return dataGridViewCountries_EA.CurrentRow.DataBoundItem as Country;
        }

        // Что выбрано в фильтре развитости: true - развитые, false - развивающиеся, null - все
        private bool? GetDevelopedFilter()
        {
            switch (comboBoxFilterDeveloped_EA.SelectedIndex)
            {
                case 1:
                    return true;
                case 2:
                    return false;
                default:
                    return null;
            }
        }

        // Пересобираем таблицу с учётом поиска, фильтров и сортировки,
        // а также обновляем статистику, гистограмму и строку состояния
        private void RefreshView(Country select = null)
        {
            Country selected = select ?? GetSelectedCountry();

            // По очереди применяем поиск, фильтр по развитости, фильтр по населению и сортировку
            List<Country> list = _service.Search(_countries, textBoxSearch_EA.Text);
            list = _service.FilterByDeveloped(list, GetDevelopedFilter());
            list = _service.FilterByMinPopulation(list, (long)numericUpDownMinPopulation_EA.Value * 1000000L);
            list = _service.Sort(list, _sortField, _sortAscending);
            _view = list;

            // Привязываем список к таблице (сначала обнуляем, чтобы таблица точно перечитала данные)
            dataGridViewCountries_EA.DataSource = null;
            dataGridViewCountries_EA.DataSource = _view;
            // Если нужно, выделяем строку с только что добавленной/изменённой страной
            if (selected != null)
            {
                int index = _view.IndexOf(selected);
                if (index >= 0 && index < dataGridViewCountries_EA.Rows.Count)
                {
                    dataGridViewCountries_EA.CurrentCell = dataGridViewCountries_EA.Rows[index].Cells[0];
                }
            }

            UpdateSortGlyphs();
            UpdateStatistics();
            UpdateHistogram();
            UpdateStatus();
        }

        // Показываем стрелочку сортировки в заголовке нужного столбца
        private void UpdateSortGlyphs()
        {
            foreach (DataGridViewColumn column in dataGridViewCountries_EA.Columns)
            {
                column.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            string property = _sortField.ToString();
            foreach (DataGridViewColumn column in dataGridViewCountries_EA.Columns)
            {
                if (column.DataPropertyName == property)
                {
                    column.HeaderCell.SortGlyphDirection = _sortAscending ? SortOrder.Ascending : SortOrder.Descending;
                }
            }
        }

        // Заполняем таблицу статистики по текущему списку _view
        private void UpdateStatistics()
        {
            CountryStatistics area = _service.CalculateStatistics(_view, NumericField.Area);
            CountryStatistics population = _service.CalculateStatistics(_view, NumericField.Population);

            dataGridViewStatistics_EA.Rows.Clear();
            dataGridViewStatistics_EA.Rows.Add("Количество", area.Count.ToString("N0"), population.Count.ToString("N0"));
            dataGridViewStatistics_EA.Rows.Add("Сумма", area.Sum.ToString("N0"), population.Sum.ToString("N0"));
            dataGridViewStatistics_EA.Rows.Add("Среднее", area.Average.ToString("N0"), population.Average.ToString("N0"));
            dataGridViewStatistics_EA.Rows.Add("Минимум", area.Min.ToString("N0"), population.Min.ToString("N0"));
            dataGridViewStatistics_EA.Rows.Add("Максимум", area.Max.ToString("N0"), population.Max.ToString("N0"));
            dataGridViewStatistics_EA.ClearSelection();
        }

        // Пересчитываем и перерисовываем гистограмму
        private void UpdateHistogram()
        {
            NumericField field = comboBoxChartField_EA.SelectedIndex == 0 ? NumericField.Area : NumericField.Population;
            double[] values = _service.GetValues(_view, field);
            panelHistogram_EA.Bins = _service.BuildHistogram(values, (int)numericUpDownChartBins_EA.Value);
            panelHistogram_EA.Caption = "Количество стран по интервалам: " + (field == NumericField.Area ? "площадь" : "население");
            panelHistogram_EA.AxisTitle = field == NumericField.Area ? "Площадь территории, км²" : "Население, чел.";
            panelHistogram_EA.Invalidate();
        }

        // Обновляем строку состояния и заголовок окна (звёздочка = есть несохранённые изменения)
        private void UpdateStatus()
        {
            toolStripStatusLabelCount_EA.Text = "Показано: " + _view.Count + " из " + _countries.Count;
            string file = string.IsNullOrEmpty(_currentPath) ? "Файл не сохранён" : _currentPath;
            toolStripStatusLabelFile_EA.Text = file + (_isModified ? "  (есть несохранённые изменения)" : "");
            Text = "Справочник стран мира" + (_isModified ? " *" : "");
        }
    }
}
