using System.Collections.Generic;
public class Program
{
    public class Perguntas()
    {
        public int per_id {  get; set; }
        public string per_title { get; set; }
        public dynamic per_correctAnswer { get; set; }
        public dynamic[] per_incorrectAnsers { get; set; }
    }
 
    public static void Main(string[] args)
    {
        List<Perguntas> perguntas = new List<Perguntas>()
        {
            new Perguntas
            {
                per_id = 1,
                per_title = "Qual é o maior planeta do Sistema Solar?",
                per_correctAnswer = "Júpiter",
                per_incorrectAnsers = ["Terra","Marte","Vênus"]
            },
            new Perguntas {
                per_id = 2,
                per_title = "Quem escreveu Dom Quixote",
                per_correctAnswer = "Miguel de Cervantes",
                per_incorrectAnsers = ["Victor Hugo","William Shakespeare","Machado de Assis"]
            },
            new Perguntas {
                per_id = 3,
                per_title = "Qual é a capital da Austrália?",
                per_correctAnswer = "Canberra",
                per_incorrectAnsers = ["Sydney","Melbourne","Brisbane"]
            },
            new Perguntas{
                per_id = 4,
                per_title = "Qual é o elemento químico representado pelo símbolo 'O'?",
                per_correctAnswer = "Oxigênio",
                per_incorrectAnsers = ["Ouro","Ouroboros","Ósmio"]
            },
            new Perguntas{
                per_id = 5,
                per_title = "Em que ano o homem pisou na Lua pela primeira vez?",
                per_correctAnswer = 1969,
                per_incorrectAnsers = [1959,1989,1899]
            },
            new Perguntas{
                per_id = 6,
                per_title = "Qual é o país com a maior população do mundo?",
                per_correctAnswer = "Índia",
                per_incorrectAnsers = ["Brasil","Indonésia","Estados Unidos"]
            },
            new Perguntas{
                per_id = 7,
                per_title = "Quem pintou a obra Mona Lisa?",
                per_correctAnswer = "Leonardo da Vinci",
                per_incorrectAnsers = ["Vincent Van Gogh","Pablo Picasso","Claude Monet"]
            },
            new Perguntas{
                per_id = 8,
                per_title = "Quantos lados tem um hexágono?",
                per_correctAnswer = 6,
                per_incorrectAnsers = [7,5,8]
            },
            new Perguntas{
                per_id = 9,
                per_title = "Qual é o idioma oficial da Argentina?",
                per_correctAnswer = "Espanhol",
                per_incorrectAnsers = ["Português","Italiano","Inglês"]
            },
            new Perguntas{
                per_id = 10,
                per_title = "Qual é o oceano que banha a costa leste do Brasil?",
                per_correctAnswer = "Oceano Atlântico",
                per_incorrectAnsers = ["Oceano Pacífico","Oceano Índico","Mar Mediterrâneo"]
            }
        };

        bool continuarJogando = true;
        while (continuarJogando)
        {
            int vida = 5;
            int pontos = 0;
            char resposta;
            Console.WriteLine("=================QUIZ DE CONHECIMENTOS GERAI=================\n");
            foreach (var per in perguntas)
            {
                var random = new Random();
                dynamic opt1, opt2, opt3, opt4;
                int optCerta = random.Next(1, 5);
                int escolha;
                Console.WriteLine(optCerta);
                Console.WriteLine($"Pergunta N°{per.per_id}: {per.per_title}");
                Console.WriteLine("-------------------------------------------------------------");

                if (optCerta == 1)
                {
                    opt1 = per.per_correctAnswer;
                    opt2 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt3 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt4 = per.per_incorrectAnsers[random.Next(1, 3)];
                    Console.WriteLine($"A) {opt1}\nB) {opt2}\nC) {opt3}\nD) {opt4} ");
                }
                else if (optCerta == 2)
                {
                    opt1 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt2 = per.per_correctAnswer;
                    opt3 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt4 = per.per_incorrectAnsers[random.Next(1, 3)];
                    Console.WriteLine($"A) {opt1}\nB) {opt2}\nC) {opt3}\nD) {opt4} ");
                }
                else if (optCerta == 3)
                {
                    opt1 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt2 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt3 = per.per_correctAnswer;
                    opt4 = per.per_incorrectAnsers[random.Next(1, 3)];
                    Console.WriteLine($"A) {opt1}\nB) {opt2}\nC) {opt3}\nD) {opt4} ");
                }
                else if (optCerta == 4)
                {
                    opt1 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt2 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt3 = per.per_incorrectAnsers[random.Next(1, 3)];
                    opt4 = per.per_correctAnswer;
                    Console.WriteLine($"A) {opt1}\nB) {opt2}\nC) {opt3}\nD) {opt4} ");
                }
                Console.WriteLine("Digite sua respota: ");
                escolha = Int16.Parse(Console.ReadLine());
                Console.WriteLine("=============================================================");
                if (escolha == optCerta)
                {
                    pontos = pontos + 10;
                    if (pontos == 100)
                    {
                        Console.WriteLine($"**************** PONTUAÇÃO MÁXIMA! ****************\n**************** {pontos} PONTOS PARABÉNS ****************");
                        break;
                    }
                    Console.WriteLine($"Parabéns! Você acertou! ganhou 10 pontos! Tem um total de: {pontos} pontos");
                    Console.WriteLine("=============================================================");
                }
                else
                {
                    vida -= 1;
                    if (vida == 0)
                    {
                        Console.WriteLine("**************** SUAS VIDAS ACABARM  ****************\n*************** GAME OVER VOCÊ PERDEU ***************");
                        break;
                    }
                    Console.WriteLine($"Que pena você errou... Tome cuidado restam apenas {vida} vidas");
                    Console.WriteLine("=============================================================");
                }
            }
            Console.WriteLine("=============================================================");
            Console.Write("Deseja continuar jogando? S/N:\n");
            resposta = Char.Parse(Console.ReadLine());
            Console.WriteLine("=============================================================");
            if (resposta.ToString().ToUpper() == "N")
            {
                continuarJogando = false;
            }
            else
            {
                Console.Clear();
            }       
        }
    }
}