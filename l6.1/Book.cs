using System;
using System.Collections.Generic;
using System.Text;

namespace l6._1
{
    internal class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;

        public string DisplayInfo()
        {
            return $"Название: {title}, Автор: {author}, Год: {year}";
        }
    }
}
