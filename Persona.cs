namespace AsignacionAsientos
{
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public int NumeroAsiento { get; set; }

        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
            NumeroAsiento = 0;
        }

        public void MostrarDatos()
        {
            Console.WriteLine(
                $"Nombre: {Nombre} | Edad: {Edad} | Asiento: {NumeroAsiento}"
            );
        }
    }
}