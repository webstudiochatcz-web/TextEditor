using System;
using System.IO;
using System.Windows.Forms;

namespace TextEditor
{
    // Класс документа, наследует TabPage
    // Содержит RichTextBox (композиция)
    public class Document : TabPage
    {
        // RichTextBox создается документом
        private RichTextBox textBox;

        // Путь к файлу
        private string name;

        // Флаг изменений
        private bool modified;

        // Конструктор документа
        public Document()
        {
            name = "";
            modified = false;
            this.Text = "Без имени";

            // Создаем RichTextBox
            textBox = new RichTextBox();
            textBox.Dock = DockStyle.Fill;
            textBox.TextChanged += TextBox_TextChanged;

            // Добавляем textBox на вкладку
            this.Controls.Add(textBox);
        }

        // Обработчик изменения текста
        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (!modified)
            {
                modified = true;
                UpdateTabTitle();
            }
        }

        // Путь к файлу
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Полное имя файла
        public string StringName
        {
            get { return name; }
        }

        // Проверка наличия имени файла
        public bool HasName
        {
            get { return !string.IsNullOrEmpty(name); }
        }

        // Короткое имя для отображения на вкладке
        public string ShortName
        {
            get
            {
                if (HasName)
                {
                    return Path.GetFileName(name);
                }
                return "Без имени";
            }
        }

        // Флаг изменений
        public bool Modified
        {
            get { return modified; }
            set
            {
                modified = value;
                UpdateTabTitle();
            }
        }

        // Текстовое поле документа (только чтение)
        public RichTextBox TextBox
        {
            get { return textBox; }
        }

        // Обновление заголовка вкладки
        private void UpdateTabTitle()
        {
            string title = ShortName;
            if (modified)
            {
                title += " *";
            }
            this.Text = title;
        }

        // Открытие файла
        public bool Open(string fileName)
        {
            try
            {
                string content = File.ReadAllText(fileName);
                textBox.Text = content;
                name = fileName;
                modified = false;
                UpdateTabTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Сохранение файла
        public bool Save()
        {
            if (!HasName)
            {
                return false;
            }

            try
            {
                File.WriteAllText(name, textBox.Text);
                modified = false;
                UpdateTabTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Сохранение файла с новым именем
        public bool SaveAs(string fileName)
        {
            try
            {
                File.WriteAllText(fileName, textBox.Text);
                name = fileName;
                modified = false;
                UpdateTabTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения файла: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}