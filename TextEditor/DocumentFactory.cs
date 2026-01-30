namespace TextEditor
{
    // Фабрика для создания документов (паттерн Factory Method)
    public static class DocumentFactory
    {
        // Фабричный метод для создания нового пустого документа
        public static Document CreateNew()
        {
            return new Document();
        }

        // Фабричный метод для создания документа из файла
        public static Document CreateFromFile(string fileName)
        {
            Document doc = new Document();
            if (doc.Open(fileName))
            {
                return doc;
            }
            return null;
        }
    }
}