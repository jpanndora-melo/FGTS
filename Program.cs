decimal salario, fgts;

Console.Write("Digite o salário bruto: ");
salario = Convert.ToDecimal(Console.ReadLine());
fgts = salario * 0.08m;
Console.WriteLine($"O valor do FGTS é: {fgts:C2}");
