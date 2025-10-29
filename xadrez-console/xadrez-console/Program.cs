using System;
using System.Text.RegularExpressions;
using tabuleiro;
using xadrez;

namespace xadrez_console
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                PartidaDeXadrez partida = new PartidaDeXadrez();

                while (!partida.terminada) // enquanto a partida for diferente de terminada, faz
                {
                    try
                    {
                        Console.Clear();
                        Tela.imprimirPartida(partida);

                        Console.WriteLine();
                        Console.Write("Origem: ");
                        Posicao origem = LerErro().toPosicao();
                        partida.validarPosicaoDeOrigem(origem);

                        bool[,] posicoesPossiveis = partida.tab.peca(origem).movimentosPossiveis();

                        Console.Clear();
                        Tela.imprimirTabuleiro(partida.tab, posicoesPossiveis);

                        Console.WriteLine();
                        Console.Write("Destino: ");
                        Posicao destino = LerErro().toPosicao();
                        partida.validarPosicaoDeDestino(origem, destino);

                        partida.realizaJogada(origem, destino);
                    }
                    catch (TabuleiroException e)
                    {
                        Console.WriteLine(e.Message);
                        Console.ReadLine();
                    }
                }
                Console.Clear();
                Tela.imprimirPartida(partida);
            }
            catch (TabuleiroException e)
            {
                Console.WriteLine(e.Message);
            }

            Console.ReadLine();

        }
        //Funcao invalidacao
        static PosicaoXadrez LerErro()
        {
            while (true) // while: enquanto - é loop, que vai passar até o valor se tornar falso
            {
                string entrada = Console.ReadLine()?.Trim(); //coleta os dados digitados pelo usuário e armazena na variavel 'entrada'
                if (!string.IsNullOrEmpty(entrada) && entrada.Length == 2) // Se diferente de espaço e tamanho 2
                {
                    entrada = entrada.ToLower(); //vai fazer a letra maiúscula ser convertida antes de validar

                    char coluna = entrada[0];
                    char linha = entrada[1];
                    
                    bool colunaValida = coluna >= 'a' && coluna <= 'h';
                    bool linhaValida = linha >= '1' && linha <= '8';
                    bool caractereInvalido = !(char.IsLetterOrDigit(coluna) && char.IsLetterOrDigit(linha));
                    bool somenteNumeros = char.IsDigit(coluna) && char.IsDigit(linha);

                    if (colunaValida && linhaValida) //testo se minha jogada é valida
                    {
                        return new PosicaoXadrez(coluna, int.Parse(linha.ToString()));
                    }
                    else if (somenteNumeros) // testo se meus caracteres sao maiusculos
                    {
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        Console.WriteLine("Somente números não são permitidos! Use uma letra (a-h) seguida de um número (1-8).");
                        Console.ResetColor();
                    }
                    else // se nenhuma das anteriores for atendida, cai nesse teste
                    {
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        Console.WriteLine("Caracteres especiais e combinações fora do arranjo não são permitidos! Use apenas letras (a-h) e números (1-8).");
                        Console.ResetColor();
                    }

                    Console.Write("Tente novamente: ");
                }
                else
                {
                   Console.ForegroundColor = ConsoleColor.DarkMagenta;
                   Console.Write("A quantidade de caracteres é: 2! Use uma letra (a-h) seguida de um número (1-8).\nTente novamente:");
                   Console.ResetColor();
                }
            }
        }
    }
}
      