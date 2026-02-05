public class BB8 : Robot
{
    int blindaje;

    public BB8(int blindaje, string nombre, string modelo) : base(nombre, modelo)
    {
        this.blindaje = blindaje;
    }
    
    public static void ActivarArmas()
    {
        System.Console.WriteLine("Armas activadas");
    }

    public static void Disparar()
    {
        System.Console.WriteLine("Estoy disparando");
        System.Console.WriteLine("..., ..., !!!");
        Random random = new Random();
        int numero = random.Next(0, 2);

        if (numero == 1)
        {
            System.Console.WriteLine("PUM!, PUM!");
            System.Console.WriteLine("Vaya, he fallado totalmente");
        }
        else
        {
            System.Console.WriteLine("PUM!, PUM!");
            System.Console.WriteLine("He dado en el blanco");
        }
    }
}