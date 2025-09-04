namespace POO.Concepts.Core
{
    // Atributos
    public class Date
    {
        private int _day;
        private int _month;
        private int _year;

        // Constructor sin parametros con valores por defecto
        public Date()
        {
            Year = 1900;
            Month = 1;
            Day = 1;
        }

        // Constructor con parametros o con sobrecarga
        public Date(int day, int month, int year)
        {
            Year = year;
            Month = month;
            Day = day;
        }

        // Propiedades
        public int Day 
        {
            get { return _day; }
            set
            {
                _day = value;
            }
        }  
        public int Month 
        {
            get { return _month; }
            set
            {
                _month = value;
            }
        }
        public int Year 
        {
            get { return _year; }
            set
            {
                _year = value;
            }
        }

        // Metodo ToString -> Sobrescribir el metodo ToString para mostrar la fecha en formato DD/MM/YYYY
        public override string ToString()
        {
            return $"{Year:0000}/{Month:00}/{Day:00}";
        }
    }
}
