using System;
using System.Collections.Generic;
using System.Text;

namespace PRAK1
{
    internal class Biblioteka
    {
        private string название;
        private string адрес;
        private int годОткрытия;
        public Biblioteka(string название, string адрес, int годОткрытия)
        {
            this.название = название;
            this.адрес = адрес;
            this.годОткрытия = годОткрытия;
        }

        // Метод для удобного вывода информации об объекте
        public override string ToString()
        {
            return $"Библиотека: {название}\n" +
                   $"Адрес: {адрес}\n" +
                   $"Год открытия: {годОткрытия}";
        }

    }
}
