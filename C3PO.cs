public class C3PO : Robot
{
    int idioma;

    public C3PO(int idioma, string nombre, string modelo) : base(nombre, modelo)
    {
        this.idioma = idioma;
    }

    public static void AñadirIdiomas()
    {
        List<string> Idiomas = new List<string>()
        {
            "Español",
            "Catalan",
            "Ingles",
        };

        System.Console.WriteLine("Añade un idoma");
        string nuevoIdioma = Console.ReadLine();

        Idiomas.Add(nuevoIdioma);

        Console.WriteLine($"Idioma {nuevoIdioma} añadido correctamente.");
        System.Console.WriteLine("-- Total de idiomas aprendidos--");

        foreach (var item in Idiomas)
        {
            System.Console.WriteLine(item);
        }
    }


    public string saludar()
    {
        string saludar = "Hola, Soy un Robotron";
        return saludar;
    }
}