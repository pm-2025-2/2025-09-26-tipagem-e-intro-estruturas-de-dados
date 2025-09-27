Console.WriteLine("Olá mundo!");
// int -> integer -> inteiro -> 32 bits
// 2^31 -- 2^31-1
// int peso = 78; // -2147483648 até 2147483647
// Console.WriteLine(peso);

var peso = 78;
var altura = 1.72;
var imc = Saude.Imc(peso, altura);
Console.BackgroundColor = ConsoleColor.Red;
Console.WriteLine("Para o peso " + peso + " e altura " + altura + " o IMC é " + imc);
// interpolação de string: $ -> string interpolada
Console.WriteLine($"Para o peso {peso} e altura {altura} o IMC é {imc}");

Console.WriteLine($"Para o peso 69Kg e altura de 1,62 o IMC é {Saude.Imc(69, 1.62)}");