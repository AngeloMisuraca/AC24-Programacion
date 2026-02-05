internal class Program
{
    private static void Main(string[] args)
    {
        bool blucleActivo = true;

        while (blucleActivo == true)
        {
            System.Console.WriteLine("--- Menu de opciones ---");
            System.Console.WriteLine("1. Generar Robot");
            System.Console.WriteLine("2. Reestablecer Robot (cambiar nombre a robot)");
            System.Console.WriteLine("3. Ver Robot Guardado");
            System.Console.WriteLine("4. Eliminar Robot");
            System.Console.WriteLine("5. Listar todos los Robots");
            System.Console.WriteLine("0. Salir");

            int opcion = Convert.ToInt32(Console.ReadLine());

            Robot miRobot = new Robot("","");

            switch (opcion)
            {
                case 1:
                    miRobot.RobotCreado();
                    break;
                case 2:
                    miRobot.CambiarNombre();
                    break;
                case 3:
                    miRobot.UltimoRobot();
                    break;
                case 4:
                    miRobot.EliminarRobot();
                    break;
                case 5:
                    miRobot.ListarRobots();
                    break;
                case 0:
                    System.Console.WriteLine("Has salido bip* bip*");
                    blucleActivo = false;
                    break;
                default:
                    System.Console.WriteLine("Eleccion no valida");
                    blucleActivo = false;
                    break;
            }
        }
    }
}

