public class Robot
{
    string nombre { get; set; }
    string modelo { get; set; }

    public Robot(string nombre, string modelo)
    {
        this.nombre = nombre;
        this.modelo = modelo;
    }

    public string GenerarNombre()
    {
        Random random = new Random();
        char letra1 = (char)random.Next('A', 'Z' + 1);
        char letra2 = (char)random.Next('A', 'Z' + 1);
        int numeros = random.Next(100, 1000);
        string nombreRobot = $"{letra1}{letra2}{numeros}";
        return nombreRobot;
    }
    public string ObtenerModelo()
    {
        Random random = new Random();
        int TipoModelo = random.Next(1, 4);

        string Modelo;

        if (TipoModelo == 1)
        {
            Modelo = "R2D2";
        }
        else if (TipoModelo == 2)
        {
            Modelo = "C3PO";
        }
        else
        {
            Modelo = "BB8";
        }

        return Modelo;
    }

    List<Robot> ListaRobots = new List<Robot>();
    int contador = 0;
    public string RobotCreado()
    {

        ListaRobots.Add(this);
        return $"Robot {GenerarNombre} - Modelo {ObtenerModelo}";
    }

    public void ListarRobots()
    {
        Console.WriteLine("--- LISTA ---");

        foreach (var robot in ListaRobots)
        {
            Console.WriteLine($"Robot: {robot.nombre} | Modelo: {robot.modelo}");
        }
    }

    public void UltimoRobot()
    {
        Robot ultimo = ListaRobots.Last();
        Console.WriteLine($"El último robot guardado es: {ultimo.nombre} - {ultimo.modelo}");
    }

    public void EliminarRobot()
    {
        System.Console.WriteLine("posicion de robot a eliminar?");
        int posicionKill = Convert.ToInt32(Console.ReadLine());

        foreach (var item in ListaRobots)
        {
            ListaRobots.RemoveAt(posicionKill);
        }
    }

    public void CambiarNombre()
    {
        Console.Write("como se llama el robot?");
        string nombreAntiguo = Console.ReadLine();
        
        for (int i = 0; i < ListaRobots.Count; i++)
        {
            if ((ListaRobots[i].nombre == nombreAntiguo))
            {
                Console.Write("introduce el nuevo nombre");
                string nuevoNombre = Console.ReadLine();

                ListaRobots[i].nombre = nuevoNombre;

                Console.WriteLine("nombre cambiado");
                break;
            }
        }
    }
}