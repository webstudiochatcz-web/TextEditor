using System;
using System.Windows.Forms;

namespace TextEditor
{
    // Класс редактора, наследует TabControl
    // Содержит RecentList (композиция через Singleton)
    // Использует Document
    public class Editor : TabControl
    {
        // Список недавних файлов
        private RecentList recentList;

        // Диалоги для работы с файлами
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        // Конструктор редактора
        public Editor()
        {
            // Получаем экземпляр RecentList
            recentList = RecentList.Instance;

            // Настраиваем TabControl
            this.Dock = DockStyle.Fill;

            // Создаем диалоги
            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Открыть файл";

            saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            saveFileDialog.Title = "Сохранить файл";
        }

        // Список недавних файлов (только чтение)
        public RecentList RecentList
        {
            get { return recentList; }
        }

        // Получение активного документа
        public Document ActiveDocument
        {
            get { return this.SelectedTab as Document; }
        }

        // Создание нового документа
        public void NewDoc()
        {
            Document doc = DocumentFactory.CreateNew();
            this.TabPages.Add(doc);
            this.SelectedTab = doc;
        }

        // Закрытие активного документа
        public bool CloseActiveDoc()
        {
            Document doc = ActiveDocument;
            if (doc == null)
            {
                return true;
            }

            // Проверяем наличие несохраненных изменений
            if (doc.Modified)
            {
                string message = "Документ \"" + doc.ShortName + "\" был изменен. Сохранить изменения?";
                DialogResult result = MessageBox.Show(message, "Сохранение",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (!SaveDoc())
                    {
                        return false;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    return false;
                }
            }

            // Закрываем вкладку
            this.TabPages.Remove(doc);
            return true;
        }

        // Открытие документа
        public void OpenDoc()
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                OpenDocByPath(openFileDialog.FileName);
            }
        }

        // Открытие документа по пути
        public void OpenDocByPath(string fileName)
        {
            // Проверяем, не открыт ли уже этот файл
            if (DocOpened(fileName))
            {
                MessageBox.Show("Этот файл уже открыт.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаем документ через фабрику
            Document doc = DocumentFactory.CreateFromFile(fileName);
            if (doc != null)
            {
                this.TabPages.Add(doc);
                this.SelectedTab = doc;

                // Добавляем в список недавних файлов
                recentList.Add(fileName);
                recentList.SaveData();
            }
        }

        // Сохранение активного документа
        public bool SaveDoc()
        {
            Document doc = ActiveDocument;
            if (doc == null)
            {
                return false;
            }

            // Если у документа нет имени, вызываем Сохранить как
            if (!doc.HasName)
            {
                return SaveDocAs();
            }

            return doc.Save();
        }

        // Сохранение активного документа с новым именем
        public bool SaveDocAs()
        {
            Document doc = ActiveDocument;
            if (doc == null)
            {
                return false;
            }

            // Устанавливаем начальное имя файла
            if (doc.HasName)
            {
                saveFileDialog.FileName = doc.Name;
            }
            else
            {
                saveFileDialog.FileName = "Новый документ.txt";
            }

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (doc.SaveAs(saveFileDialog.FileName))
                {
                    // Добавляем в список недавних файлов
                    recentList.Add(saveFileDialog.FileName);
                    recentList.SaveData();
                    return true;
                }
            }

            return false;
        }

        // Открытие документа из списка недавних по индексу
        public void OpenDocByRecentIndex(int index)
        {
            if (index >= 0 && index < recentList.Count)
            {
                OpenDocByPath(recentList[index]);
            }
        }

        // Проверка, открыт ли документ с указанным именем
        public bool DocOpened(string fileName)
        {
            foreach (TabPage tab in this.TabPages)
            {
                Document doc = tab as Document;
                if (doc != null && doc.HasName)
                {
                    if (string.Equals(doc.Name, fileName, StringComparison.OrdinalIgnoreCase))
                    {
                        // Переключаемся на открытый документ
                        this.SelectedTab = doc;
                        return true;
                    }
                }
            }
            return false;
        }

        // Закрытие всех документов
        public bool CloseAllDocs()
        {
            while (this.TabPages.Count > 0)
            {
                this.SelectedIndex = 0;
                if (!CloseActiveDoc())
                {
                    return false;
                }
            }
            return true;
        }
    }
}