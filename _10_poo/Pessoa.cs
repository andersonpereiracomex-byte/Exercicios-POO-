namespace _10_poo;

public class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public void ExibirInformacoes()
    {
        Console.WriteLine($"Nome: {Nome} - Idade: {Idade}");
    }
}