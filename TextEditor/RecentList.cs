using System;
using System.Collections.Generic;
using System.IO;

namespace TextEditor
{
    // Класс списка недавних файлов
    // Наследует List<string>
    // Реализует паттерн Singleton
    public class RecentList : List<string>
    {
        // Максимальное количество файлов в списке
        private const int MaxCount = 5;

        // Единственный экземпляр
        private static RecentList instance;

        // Объект для синхронизации потоков
        private static readonly object lockObject = new object();

        // Путь к файлу настроек
        private string settingsPath;

        // Приватный конструктор
        private RecentList()
        {
            // Определяем путь к файлу настроек в папке приложения
            string appFolder = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            settingsPath = Path.Combine(appFolder, "recent.txt");
        }

        // Получение единственного экземпляра
        public static RecentList Instance
        {
            get
            {
                // Двойная проверка блокировки для потокобезопасности
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new RecentList();
                        }
                    }
                }
                return instance;
            }
        }

        // Добавление файла в список
        public void Add(string fileName)
        {
            // Удаляем файл если он уже есть в списке
            base.Remove(fileName);

            // Добавляем в начало списка
            base.Insert(0, fileName);

            // Ограничиваем размер списка
            while (base.Count > MaxCount)
            {
                base.RemoveAt(base.Count - 1);
            }
        }

        // Сохранение списка в файл
        public void SaveData()
        {
            try
            {
                File.WriteAllLines(settingsPath, this);
            }
            catch (Exception)
            {
                // Игнорируем ошибки сохранения настроек
            }
        }

        // Загрузка списка из файла
        public void LoadData()
        {
            try
            {
                if (File.Exists(settingsPath))
                {
                    string[] lines = File.ReadAllLines(settingsPath);
                    base.Clear();
                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrEmpty(line) && base.Count < MaxCount)
                        {
                            base.Add(line);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Игнорируем ошибки загрузки настроек
            }
        }
    }
}