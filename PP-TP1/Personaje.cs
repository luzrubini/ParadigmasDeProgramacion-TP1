namespace PP_TP1
{
    // TODO: Consultar ¿Antiguedad se calcula desde ingreso o creación?
    // ¿Las fechas de creacion e ingreso pueden ser cualquier valor o solo hoy?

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

        public int ID { get; set; }
        public string Nombre { get; set; }
        public ClasePersonaje Clase { get; set; }
        public int Nivel { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public bool Activo { get; set; }
        public int MisionesCompletadas { get; set; }

        public int Edad
        {
            get
            {
                int edad = DateTime.Now.Year - FechaCreacion.Year;
                if (DateTime.Now < FechaCreacion.AddYears(edad))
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
            FechaCreacion = DateTime.Now;
            FechaIngreso = DateTime.Now;
            Activo = true;
            MisionesCompletadas = 0;
        }

        public Personaje(int id, string nombre, ClasePersonaje clase, int nivel,
            DateTime fechaCreacion, DateTime fechaIngreso, bool activo, int misionesCompletadas)
        {
            ID = id;
            Nombre = nombre;
            Clase = clase;
            Nivel = nivel;
            FechaCreacion = fechaCreacion;
            FechaIngreso = fechaIngreso;
            Activo = activo;
            MisionesCompletadas = misionesCompletadas;
        }

        public int Antiguedad(string unidad)
        {
            DateTime hoy = DateTime.Now;
            int años = hoy.Year - FechaIngreso.Year;
            if (hoy < FechaIngreso.AddYears(años))
                años--;

            int meses = años * 12 + hoy.Month - FechaIngreso.Month;
            int dias = (hoy - FechaIngreso).Days;

            return unidad.ToLower() switch
            {
                "años" => años,
                "meses" => meses,
                "dias" => dias,
                _ => 0
            };
        }

        public int MisionesRestantes() => TOTAL_MISIONES - MisionesCompletadas;

        public int EdadDeIngreso()
        {
            int edad = FechaIngreso.Year - FechaCreacion.Year;
            if (FechaIngreso < FechaCreacion.AddYears(edad))
                edad--;
            return Math.Max(edad, 0);
        }

        ~Personaje()
        {
            Console.WriteLine($"Personaje eliminado: {ID} - {Nombre} - {Clase}");
        }
    }
}