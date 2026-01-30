using System;
using System.Windows.Forms;

namespace TextEditor
{
    // Главная форма приложения
    // Создает Editor (композиция)
    // Использует RecentList (через Editor)
    public partial class MainForm : Form
    {
        // Редактор создается формой
        private Editor editor;

        // Конструктор формы
        public MainForm()
        {
            InitializeComponent();

            // Создаем редактор
            editor = new Editor();
            this.Controls.Add(editor);
            editor.BringToFront();
        }

        // Загрузка формы
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Загружаем список недавних файлов
            editor.RecentList.LoadData();
            UpdateRecentMenu();

            // Создаем новый документ при запуске
            editor.NewDoc();
        }

        // Обновление меню недавних файлов
        private void UpdateRecentMenu()
        {
            recentToolStripMenuItem.DropDownItems.Clear();

            // Используем RecentList через Editor
            RecentList recentList = editor.RecentList;

            if (recentList.Count == 0)
            {
                ToolStripMenuItem emptyItem = new ToolStripMenuItem("(пусто)");
                emptyItem.Enabled = false;
                recentToolStripMenuItem.DropDownItems.Add(emptyItem);
            }
            else
            {
                for (int i = 0; i < recentList.Count; i++)
                {
                    ToolStripMenuItem item = new ToolStripMenuItem();
                    item.Text = (i + 1) + ". " + recentList[i];
                    item.Tag = i;
                    item.Click += RecentItem_Click;
                    recentToolStripMenuItem.DropDownItems.Add(item);
                }
            }
        }

        // Обработчик клика по элементу меню недавних файлов
        private void RecentItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = sender as ToolStripMenuItem;
            if (item != null && item.Tag is int)
            {
                editor.OpenDocByRecentIndex((int)item.Tag);
                UpdateRecentMenu();
            }
        }

        // Обработчик меню New
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            editor.NewDoc();
        }

        // Обработчик меню Open
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            editor.OpenDoc();
            UpdateRecentMenu();
        }

        // Обработчик меню Save
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            editor.SaveDoc();
            UpdateRecentMenu();
        }

        // Обработчик меню Save As
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            editor.SaveDocAs();
            UpdateRecentMenu();
        }

        // Обработчик меню Close
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            editor.CloseActiveDoc();
        }

        // Обработчик меню Exit
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Обработчик закрытия формы
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Закрываем все документы с проверкой сохранения
            if (!editor.CloseAllDocs())
            {
                e.Cancel = true;
            }
        }
    }
}