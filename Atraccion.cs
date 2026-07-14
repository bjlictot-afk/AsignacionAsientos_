using System.Collections.Generic;

namespace AsignacionAsientos
{
    public class Atraccion
    {
        private Queue<Persona> cola;
        private List<Persona> asistentes;
        private int capacidad = 30;


        public Atraccion()
        {
            cola = new Queue<Persona>();
            asistentes = new List<Persona>();
        }


        public void AgregarPersona(Persona persona)
        {
            if (asistentes.Count + cola.Count < capacidad)
            {
                cola.Enqueue(persona);
                Console.WriteLine("Persona agregada a la cola.");
            }
            else
            {
                Console.WriteLine("No hay más espacios disponibles.");
            }
        }


        public void AsignarAsiento()
        {
            if (cola.Count > 0)
            {
                Persona persona = cola.Dequeue();

                persona.NumeroAsiento = asistentes.Count + 1;

                asistentes.Add(persona);

                Console.WriteLine(
                    $"{persona.Nombre} recibió el asiento {persona.NumeroAsiento}"
                );
            }
            else
            {
                Console.WriteLine("No hay personas esperando.");
            }
        }


        public void MostrarCola()
        {
            Console.WriteLine("\nPersonas en espera:");

            foreach(Persona p in cola)
            {
                Console.WriteLine($"- {p.Nombre}");
            }
        }


        public void MostrarAsistentes()
        {
            Console.WriteLine("\nAsientos asignados:");

            foreach(Persona p in asistentes)
            {
                p.MostrarDatos();
            }
        }
    }
}