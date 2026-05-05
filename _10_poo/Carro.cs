namespace _10_poo;

public class Carro
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public void ExibirInformacoes()
    {
        Console.WriteLine($"Marca: {Marca} - Modelo: {Modelo}");
    }
}