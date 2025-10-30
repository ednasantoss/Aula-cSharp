// Exercícios DotNet - Variáveis, Condicionais e Switch

//Variáveis e Tipos

#region 
// 1 Declaração e impressão
// Declare variáveis nome (string), idade (int) e status (bool). Imprima cada uma usando Console.WriteLine().

//string nome = "Edna";
//int idade = 23;
//bool status = true;

//Console.WriteLine("Edna");
//Console.WriteLine(23);
//Console.WriteLine(status);
#endregion

#region 
// 2 Entrada do usuário
// Peça para o usuário digitar seu nome e idade, e depois exiba a mensagem: "Olá [nome], você tem [idade] anos!".

/* Console.WriteLine("Digite seu nome:");
string nome2 = Console.ReadLine();
Console.WriteLine("Digite sua idade:");
int idade1 = int.Parse(Console.ReadLine());
Console.WriteLine($"Olá {nome}, você tem {idade} anos!"); */
#endregion

#region 
// 3 Conversão de tipos
// Leia a idade do usuário como string (Console.ReadLine()) e converta para int antes de fazer comparações.
/*Console.WriteLine("Qual a tua idade?");
int idade2 = int.Parse(Console.ReadLine()); 

if (idade2 > 18)
{
    Console.WriteLine("Você pode dirigir!");

} else {

    Console.WriteLine("Você não pode dirigir!");
} */
#endregion

#region 
// Condicionais (if/else)

// 1. Maior ou menor de idade
// Leia a idade do usuário e imprima "Menor de idade" se for < 18, caso contrário "Maior de idade".
/*Console.WriteLine("Qual é a tua idade?");

if (idade >= 18)
{
    Console.WriteLine("Maior de Idade");

}
else
{
    Console.WriteLine("Menor de idade");
} */
#endregion

#region 
// 2. Classificação por idade
//Use if/else if/else para classificar:

//≤12 → Criança

//13–17 → Adolescente

//18–49 → Adulto

// ≥50 → Idoso

/* Console.WriteLine("Em que faixa etária tu se enquadra?");
int idade1 = int.Parse(Console.ReadLine());

if (idade1 <= 12)
{
    Console.WriteLine("Criança");

}
else if (idade1 > 12 && idade1 <= 17)
{

    Console.WriteLine("Adolescente");

}
else if (idade1 > 18 && idade1 <= 49)
{
    Console.WriteLine("Adulto");

}
else

{
    Console.WriteLine("Idoso");
}
*/
#endregion

#region 
// 3. Número positivo, negativo ou zero
// Leia um número e informe se ele é positivo, negativo ou zero.

/*Console.WriteLine("Digite um número:");
int numero = int.Parse(Console.ReadLine());

if (numero < 1)
{
    Console.WriteLine("Numero Negativo");

} else if (numero > 1)
{
    Console.WriteLine("Numero Positivo");
} else
{
    Console.WriteLine("Zero");
} */

#endregion

#region 
// 4. Verificação de par ou ímpar
// Leia um número e informe se ele é par ou ímpar.

/*Console.WriteLine("Digite um número:");
int numero = int.Parse(Console.ReadLine());

if ( numero % 2 == 0 )
{
    Console.WriteLine("Numero é par");
} else
{
    Console.WriteLine("Número é impar");
}*/

// 5. Maior entre três números
// Leia três números e descubra qual é o maior.

/* Console.WriteLine($"O maior número é: {maior}");
int num1 = int.Parse(Console.ReadLine()); 
int num2 = int.Parse(Console.ReadLine());
int num3 = int.Parse(Console.ReadLine());
*/
#endregion

#region 
// 6. Desconto baseado em idade
// Se a idade for ≤12 ou ≥60, aplicar 50% de desconto; caso contrário, preço normal.

/*Console.WriteLine("Quantos anos tu tem?");
int idade = int.Parse(Console.ReadLine());

if (idade <= 12 || idade >= 60)
{
    Console.WriteLine("Desconto de 50% Aplicado!");

} else {
    Console.WriteLine("Não teve desconto!");
} */
#endregion

#region 
// 7. Verificação de senha
//Leia uma senha digitada pelo usuário e informe "Acesso liberado" se for igual a "1234", caso contrário "Acesso negado".

/* Console.WriteLine("Digite sua senha:");
int senha = int.Parse(Console.ReadLine());

if (senha == 1234)
{
    Console.WriteLine("Acesso Liberado!");
} else
{
    Console.WriteLine("Acesso negado.");
} */
#endregion

#region 
// Switch 

// 1. Dia da Semana 
// Leia um número de 1 a 7 e use switch para exibir o dia correspondente.

// Console.Write("Digite um número de 1 a 7: ");
//         int numero = int.Parse(Console.ReadLine());

//         switch (numero)
//         {
//             case 1:
//                 Console.WriteLine("Domingo");
//                 break;
//             case 2:
//                 Console.WriteLine("Segunda-feira");
//                 break;
//             case 3:
//                 Console.WriteLine("Terça-feira");
//                 break;
//             case 4:
//                 Console.WriteLine("Quarta-feira");
//                 break;
//             case 5:
//                 Console.WriteLine("Quinta-feira");
//                 break;
//             case 6:
//                 Console.WriteLine("Sexta-feira");
//                 break;
//             case 7:
//                 Console.WriteLine("Sábado");
//                 break;
//             default:
//                 Console.WriteLine("Número inválido. Digite um número de 1 a 7.");
//                 break;
//         } 
#endregion

#region 
// 2. Mês do ano
// Leia um número de 1 a 12 e use switch para mostrar o mês correspondente.

// Console.Write("Digite um número de 1 a 12: ");
// string mes = Console.ReadLine().Trim();
//     switch (mes) {

// case "1":
//     Console.WriteLine("Janeiro");
//     break;

// case "2":
//     Console.WriteLine("Fevereiro");
//     break;

// case "3":
//     Console.WriteLine("Março");
//     break;

// case "4":
//     Console.WriteLine("Abril");
//     break;

// case "5":
//     Console.WriteLine("Maio");
//     break;

// case "6":
//     Console.WriteLine("Junho");
//     break;

// case "7":
//     Console.WriteLine("Julho");
//     break;

// case "8":
//     Console.WriteLine("Agosto");
//     break;

// case "9":
//     Console.WriteLine("Setembro");
//     break;

// case "10":
//     Console.WriteLine("Outubro");
//     break;

// case "11":
//     Console.WriteLine("Novembro");
//     break;

// default:
//     Console.WriteLine("Dezembro");
//     break;
// }
#endregion

#region 
// 3. Faixa etária usando switch moderno
// Leia a idade e use o switch com padrões relacionais (<, >=, and) para exibir: Criança, Adolescente, Adulto, 50+.

// Console.Write("Digite sua idade: ");
// int idade = int.Parse(Console.ReadLine());

// string faixaEtaria = idade

// switch {
//     < 12 => "Criança",
//     >= 12 and < 18 => "Adolescente",
//     >= 18 and < 50 => "Adulto",
//     _ => "50+" // default para 50 ou mais
// };

// Console.WriteLine($"Faixa etária: {faixaEtaria}");
#endregion

#region 
// 4. Nota escolar
// Leia uma nota (0 a 100) e use switch ou if para imprimir o conceito:
// 90 - 100 -> A
// 80 - 89 -> B
// 70 - 79 -> C
// 60 - 69 -> D
// <60 -> F

// Console.Write("Digite a nota (0 a 100): ");
// int nota = int.Parse(Console.ReadLine());

// string notaFinal = nota

// switch {
//     >= 90 and <= 100 => "A",
//     >= 80 and < 90 => "B",
//     >= 70 and < 80 => "C",
//     >= 60 and < 70 => "D",
//     >= 0 and < 60 => "F",
//     _ => "Nota inválida"
// };

// Console.WriteLine($"Nota Final: {notaFinal}");
#endregion

#region 
// 5. Escolha de fruta 
// Leia o nome de uma fruta (maça, banana, laranja, uva) e use switch para exibir uma mensagem diferente para cada fruta. Use default para frutas não.

// Console.Write("Digite o nome de uma fruta: ");
// string fruta = Console.ReadLine().ToLower();

// switch (fruta) {
//     case "maçã":
//         Console.WriteLine("Suco natural de Maçã é muito bom");
//         break;

//     case "banana":
//         Console.WriteLine("Banana para fazer vitamina");
//         break;

//     case "laranja":
//         Console.WriteLine("Suco de Laranja sem tirar a polpa da fruta é oque da mais benificio ao nosso organismo");
//         break;

//     case "uva":
//         Console.WriteLine("É dificil parar de comer uvas quando se tem uma caixa cheia");
//         break;

//     case "abacate":
//         Console.WriteLine("Uma vitamina muito saborosa e minha favorita");
//         break;


//     default:
//         Console.WriteLine("Inexistente");
//         break;
// }
#endregion



#region 
// Comentários
// Console.WriteLine("Qualquer coisa");
// e = &&
// ou = ||
// igual ==
#endregion

#region 
// 1. VARIÁVEIS E TIPOS

// var n = 10;
// int x = 1;
// double preco = 10.50;
// char inicial = 'E';
// string nome = "Edna";
// bool status = true;
// int idade = 23;

// Console.WriteLine($"Status: {status}");
// Console.WriteLine($"Nome: {nome}");
// Console.WriteLine($"Idade: {idade}");

// // 2. Condicionais 

// //condicional simples

// if (idade < 18)
// {
//     Console.WriteLine("Pessoa é menor de idade");
// }
// else
// {
//     Console.WriteLine("Pessoa é maior de idade");
// }

// //Condicional Aninhado ou Composta
// if (idade > 12 && idade < 18)
// {

//     Console.WriteLine("Adolescente");

// }
// else if (idade >= 18)
// {
//     Console.WriteLine("Pessoa é maior de idade");

// }
// else
// {
//     Console.WriteLine("50+");
// }

// /* 
// Se a pessoa for menor do que 12 anos, é uma criança
// Se ela tiver entre 12 e 18 anos é um adolescente
// Se ela tiver entre 18 e 50 anos é maior de idade
// Se não ela é 50+ 
// */

// if (idade <= 12)
// {
//     Console.WriteLine("Criança");

// }
// else if (idade > 12 && idade < 18)

// {
//     Console.WriteLine("Adolescente");

// }
// else if (idade >= 18 && idade < 50)

//     Console.WriteLine("Adulto");

// else
// {

//     Console.WriteLine("50+");
// }

// // Switch exemplos

// Console.WriteLine("Escolha uma opção: ");
// Console.WriteLine("1 - ver saldo");
// Console.WriteLine("2 - Fazer depósito");
// Console.WriteLine("3 - Sair");

// string opcao = Console.ReadLine();

// switch (opcao)
// {
//     case "1":
//         Console.WriteLine("Seu saldo é R$ 1000,00");
//         break;

//     case "2":
//         Console.WriteLine("Depósito realizado com sucesso");
//         break;
//     case "3":
//         Console.WriteLine("Saindo do sistema...");
//         break;
//     default:
//         Console.WriteLine("Opção inválida.");
//         break;
// }

// # region Entrada de Dados
// // Entrada de Dados
// /* Pedir para o usuário digitar a idade*/
// Console.WriteLine("Digite a sua Idade: ");
// int idade1 = int.Parse(Console.ReadLine());

// /* Pedir para o usuário digitar o ano*/
// Console.WriteLine("Digite o seu Ano: ");
// int ano = int.Parse(Console.ReadLine());

// // int idade2 = Console.ReadLine(); // DÁ ERRO!
// /*
//     Pois não podemos atribuir o valor de uma entrada string em uma variável tipo inteiro. Precisamos
//     converter o tipo para que então o programa possa tratar da maneira que estamos desenvolvendo
// */

// switch (ano)
// {
//     case 1994: // ifs
//         Console.WriteLine("Ano de Copa");
//         break;

//     case 1992:
//         Console.WriteLine("Ano de Olimpíadas");
//         break;


//     default: // else
//         Console.WriteLine("Não foi Copa");
//         break;
// }
// // Lê a tecla que o usuário digitou
// Console.ReadKey();
// #endregion
#endregion