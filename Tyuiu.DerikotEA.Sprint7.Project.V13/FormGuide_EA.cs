namespace Tyuiu.DerikotEA.Sprint7.Project.V13
{
    // Окно с руководством пользователя
    public class FormGuide_EA : Form
    {
        private RichTextBox richTextBoxGuide_EA;
        private Button buttonClose_EA;
        private Panel panelBottom_EA;

        public FormGuide_EA()
        {
            // Настройки окна
            Name = "FormGuide_EA";
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Руководство пользователя";
            MinimumSize = new Size(520, 400);
            Size = new Size(680, 560);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;

            // Поле с текстом руководства (только для чтения)
            richTextBoxGuide_EA = new RichTextBox
            {
                Name = "richTextBoxGuide_EA",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(12),
                Text = GuideText
            };

            // Кнопка "Закрыть"
            buttonClose_EA = new Button
            {
                Name = "buttonClose_EA",
                Text = "Закрыть",
                DialogResult = DialogResult.OK,
                Size = new Size(100, 30),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                Location = new Point(560, 8)
            };

            // Нижняя панель, на которой лежит кнопка
            panelBottom_EA = new Panel
            {
                Name = "panelBottom_EA",
                Dock = DockStyle.Bottom,
                Height = 46
            };
            panelBottom_EA.Controls.Add(buttonClose_EA);
            // При изменении размера окна держим кнопку справа
            panelBottom_EA.Resize += (sender, e) =>
            {
                buttonClose_EA.Left = panelBottom_EA.ClientSize.Width - buttonClose_EA.Width - 12;
            };

            Controls.Add(richTextBoxGuide_EA);
            Controls.Add(panelBottom_EA);
            // Enter и Esc закрывают окно
            AcceptButton = buttonClose_EA;
            CancelButton = buttonClose_EA;
        }

        // Текст руководства (константа, чтобы не менять его из кода)
        private const string GuideText =
            "ПРЕДМЕТНАЯ ОБЛАСТЬ: ГЕОГРАФИЯ\n\n" +
            "Программа хранит справочник стран: название, столица, площадь территории, " +
            "признак экономической развитости, население, преобладающая национальность и примечание. " +
            "Данные сохраняются в CSV-файле (разделитель — точка с запятой, кодировка UTF-8).\n\n" +
            "ГЛАВНОЕ ОКНО\n" +
            "• Меню и панель инструментов — работа с файлом и записями.\n" +
            "• Таблица слева — список стран. Щелчок по заголовку столбца сортирует данные, " +
            "повторный щелчок меняет направление. Двойной щелчок по строке открывает редактирование.\n" +
            "• Панель над таблицей — поиск, фильтрация и сортировка.\n" +
            "• Справа — статистика по отображаемым данным и гистограмма.\n\n" +
            "РАБОТА С ФАЙЛОМ\n" +
            "• Открыть (Ctrl+O) — загрузить данные из CSV-файла.\n" +
            "• Сохранить (Ctrl+S) — записать изменения в текущий файл.\n" +
            "• Сохранить как — записать данные в новый файл.\n" +
            "При запуске автоматически открывается файл Data\\countries.csv рядом с программой.\n\n" +
            "РАБОТА С ЗАПИСЯМИ\n" +
            "• Добавить (Ctrl+N) — открыть окно ввода новой страны.\n" +
            "• Изменить (Ctrl+E) — изменить выбранную страну.\n" +
            "• Удалить (клавиша Delete или кнопка на панели) — удалить выбранную страну после подтверждения.\n\n" +
            "ПОИСК, ФИЛЬТР, СОРТИРОВКА\n" +
            "• Поиск ищет введённый текст в названии, столице, национальности и примечании.\n" +
            "• Фильтр «Развитость» показывает все, только развитые или только развивающиеся страны.\n" +
            "• Фильтр «Население от» оставляет страны с населением не меньше указанного (в миллионах).\n" +
            "• Кнопка «Сбросить» возвращает все условия в исходное состояние.\n\n" +
            "СТАТИСТИКА И ГРАФИК\n" +
            "Для площади и населения вычисляются количество, сумма, среднее, минимум и максимум. " +
            "Гистограмма показывает, сколько стран попадает в каждый интервал значений. " +
            "Показатель и число интервалов выбираются над графиком. " +
            "Статистика и график пересчитываются при любом изменении данных, поиска и фильтров.\n\n" +
            "ПРИМЕЧАНИЕ\n" +
            "Данные в примере приблизительные и используются только в учебных целях.";
    }
}
