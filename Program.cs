namespace AsignacionAsientos
{
    class Program
    {
        static void Main(string[] args)
        {
            Atraccion atraccion = new Atraccion();

            int opcion;


            do
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine(" ASIGNACION DE ASIENTOS");
                Console.WriteLine("==============================");

                Console.WriteLine("1. Registrar persona");
                Console.WriteLine("2. Asignar asiento");
                Console.WriteLine("3. Mostrar cola");
                Console.WriteLine("4. Consultar asistentes");
                Console.WriteLine("5. Salir");

                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());


                switch(opcion)
                {

                    case 1:

                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Edad: ");
                        int edad = int.Parse(Console.ReadLine());


                        Persona persona = new Persona(nombre, edad);

                        atraccion.AgregarPersona(persona);

                    break;



                    case 2:

                        atraccion.AsignarAsiento();

                    break;



                    case 3:

                        atraccion.MostrarCola();

                    break;



                    case 4:

                        atraccion.MostrarAsistentes();

                    break;



                    case 5:

                        Console.WriteLine("Programa finalizado.");

                    break;



                    default:

                        Console.WriteLine("Opción incorrecta.");

                    break;
                }


            }while(opcion != 5);


        }
    }
}