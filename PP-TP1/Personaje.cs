namespace PP_TP1
{
    public enum ClasePersonaje
    {
        Guerrero,
        Mago,
        Arquero,
        Clerigo,
        Asesino,
        Paladin
    }

    public class Personaje
    {
        private const int TOTAL_MISIONES = 100;
        private DateTime _fechaCreacion;
        private DateTime _fechaIngreso;
        private int _misionesCompletadas;

        public int ID { get; set; }
        public string Nombre { get; set; }
        public ClasePersonaje Clase { get; set; }
        public int Nivel { get; set; }
        public DateTime FechaCreacion { set { _fechaCreacion = value; } }
        public DateTime FechaIngreso { set { _fechaIngreso = value; } }
        public bool Activo { get; set; }
        public int MisionesCompletadas { set { _misionesCompletadas = value; } }

        public int Edad
        {
            get
            {
                int edad = DateTime.Now.Year - _fechaCreacion.Year;
                if (DateTime.Now < _fechaCreacion.AddYears(edad))
                    edad--;
                return edad;
            }
        }

        public Personaje()
        {
            ID = 0;
            Nombre = " ";
            Clase = ClasePersonaje.Guerrero;
            Nivel = 1;
            _fechaCreacion = DateTime.Now;
            _fechaIngreso = DateTime.Now;
            Activo = true;
            _misionesCompletadas = 0;
        }

        public Personaje(int id, string nombre, ClasePersonaje clase, int nivel,
            DateTime fechaCreacion, DateTime fechaIngreso, bool activo, int misionesCompletadas)
        {
            ID = id;
            Nombre = nombre;
            Clase = clase;
            Nivel = nivel;
            _fechaCreacion = fechaCreacion;
            _fechaIngreso = fechaIngreso;
            Activo = activo;
            _misionesCompletadas = misionesCompletadas;
        }

        public void ActualizarMisiones(int misionesCompletadas)
        {
            _misionesCompletadas = misionesCompletadas;
        }

        public void ActualizarFechas(DateTime fechaCreacion, DateTime fechaIngreso)
        {
            _fechaCreacion = fechaCreacion;
            _fechaIngreso = fechaIngreso;
        }

        public DateTime ObtenerFechaCreacion() => _fechaCreacion;
        public DateTime ObtenerFechaIngreso() => _fechaIngreso;
        public int ObtenerMisionesCompletadas() => _misionesCompletadas;

        public int Antiguedad(string unidad)
        {
            DateTime hoy = DateTime.Now;
            int años = hoy.Year - _fechaIngreso.Year;
            if (hoy < _fechaIngreso.AddYears(años))
                años--;

            int meses = años * 12 + hoy.Month - _fechaIngreso.Month;
            int dias = (hoy - _fechaIngreso).Days;

            return unidad.ToLower() switch
            {
                "años" => años,
                "meses" => meses,
                "dias" => dias,
                _ => 0
            };
        }

        public int MisionesRestantes() => TOTAL_MISIONES - _misionesCompletadas;

        public int EdadDeIngreso()
        {
            int edad = DateTime.Now.Year - _fechaCreacion.Year;
            if (DateTime.Now < _fechaCreacion.AddYears(edad))
                edad--;
            return Math.Max(edad, 0);
        }
        ~Personaje()
        {
            Console.WriteLine($"Finalizador ejecutado: {ID}");
        }

    }
}