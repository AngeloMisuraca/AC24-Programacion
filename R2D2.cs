public class R2D2 : Robot
{
    int energia;

    public R2D2(int energia, string nombre, string modelo) : base(nombre, modelo)
    {
        this.energia = energia;
    }

    public string ActivarRadar()
    {
        string ActivarRadar = "Activando Radar";
        return ActivarRadar;
    }

    public string Rodar()
    {
        string rodar = "Soy un Robot giratotio wuooo!! wuooo!! wuooo!!";
        return rodar;
    }
}

