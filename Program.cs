using System;

namespace xssdetector
{
    class Detector
    {
        static int CalcularNivelAtaque(string texto, string[] padroes)
        {

            int quantPadroes = 0;

            foreach(string i in padroes)
            {
                if (texto.Contains(i))
                {
                    quantPadroes += 1;
                }
            }

            return quantPadroes;
        }

        static void Main()
        {

            string[] padroes = new string[] {"<script>", "</script>", "javascript:", "onerror=", "OnLoad=", "JavaScript:"};

            for (int i = 0; i < padroes.Length; i++)
            {
                padroes[i] = padroes[i].ToLower();
            }

            while (true)
            {
                Console.WriteLine("Coloque o seu texto: ");
                string? texto = Console.ReadLine(); 

                if (texto == null)
                {
                    continue;
                }

                texto = texto.ToLower();

                if (texto == "exit")
                {
                    break;
                }

                switch (CalcularNivelAtaque(texto, padroes))
                {
                    
                    case 0:
                        Console.WriteLine("Seguro.");
                        break;

                    case 1:
                        Console.WriteLine("Suspeito");
                        break;

                    case 2:
                        Console.WriteLine("Perigoso");
                        break;

                    case 3:
                        Console.WriteLine("Ataque Crítico.");
                        break;
                    default:
                    Console.WriteLine("Ataque Extremamente Crítico.");
                    break;

                }
            }
        }
    }
}