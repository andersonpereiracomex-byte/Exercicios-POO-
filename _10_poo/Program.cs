using _10_poo;

Carro carro1 = new Carro();
{
    carro1.Marca = "Toyota";
    carro1.Modelo = "Corolla";
}

Carro carro2 = new Carro();
{
    carro2.Marca = "Honda";
    carro2.Modelo = "Civic";
}

Carro carro3 = new Carro();
{
    carro3.Marca = "Ford";
    carro3.Modelo = "Mustang";
}

///carro1.ExibirInformacoes();

Pessoa pessoa1 = new Pessoa();
{
    pessoa1.Nome = "João";
    pessoa1.Idade = 30;
}

Pessoa pessoa2 = new Pessoa();
{
    pessoa2.Nome = "Maria";
    pessoa2.Idade = 25;
}

///pessoa1.ExibirInformacoes();


Produto produto1 = new Produto();
{
    produto1.Nome = "Notebook";
    produto1.Preco = 2500.00;
}

Produto produto2 = new Produto();
{
    produto2.Nome = "Smartphone";
    produto2.Preco = 1500.00;
}

///produto1.ExibirInformacoes();


ContaBancaria cliente1 = new ContaBancaria();
{
    cliente1.Titular = "Carlos";
    cliente1.Saldo = 5000.00;
}

ContaBancaria cliente2 = new ContaBancaria();
{
    cliente2.Titular = "Ana";
    cliente2.Saldo = 3000.00;
}

///cliente1.ExibirSaldo();

Aluno aluno1 = new Aluno();
{ 
    aluno1.Nome = "Pedro";
    aluno1.Nota = 8.5;
}

Aluno aluno2 = new Aluno();
{
    aluno2.Nome = "Luiza";
    aluno2.Nota = 6.0;
}

Aluno aluno3 = new Aluno();
{
    aluno3.Nome = "Mariana";
    aluno3.Nota = 7.0;
}

aluno1.ExibirNota();
aluno2.ExibirNota();      
aluno3.ExibirNota();