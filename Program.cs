Aluno aluno1 = new Aluno();


Console.WriteLine("Digite seu primeiro nome: ");
aluno1.Nome = Console.ReadLine();

Console.WriteLine("Digite seu sobrenome: ");
aluno1.sobrenome = Console.ReadLine();

Console.WriteLine("Insira sua idade: ");
aluno1.Idade = int.Parse(Console.ReadLine());

Console.WriteLine("Informe seu curso: ");
aluno1.Curso = Console.ReadLine();

Aluno aluno2 = new Aluno();


Console.WriteLine("Digite seu primeiro nome: ");
aluno2.Nome = Console.ReadLine();


Console.WriteLine("Digite seu sobrenome: ");
aluno2.sobrenome = Console.ReadLine();


Console.WriteLine("Insira sua idade: ");
aluno2.Idade = int.Parse(Console.ReadLine());


Console.WriteLine("Informe seu curso: ");
aluno2.Curso = Console.ReadLine();


string exibir1 = aluno1.ExibirInformacoes();
string exibir2 = aluno2.ExibirInformacoes();


Console.WriteLine(exibir1);
Console.WriteLine(exibir2);