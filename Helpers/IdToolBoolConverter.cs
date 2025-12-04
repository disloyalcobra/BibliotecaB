using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaB.Helpers
{
    public class IdToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int id)
            {
                return id > 0;
            }
            if (value is long longId)
            {
                return longId > 0;
            }
            // Si el valor no es un número válido o es nulo, asumimos modo Creación
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Este conversor es unidireccional, no se necesita implementación de ConvertBack
            throw new NotImplementedException();
        }
    }
}
