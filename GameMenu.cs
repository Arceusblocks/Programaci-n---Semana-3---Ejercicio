using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3Semana3
{
    internal class GameMenu : Menu
    {
        public override void Execute()
        {
            Console.WriteLine("Juego RPG por turnos");

            string playerName = ReadNonEmpty("Nombre del jugador:");
            int playerHp = ReadIntInRange("Vida (1-100):", 1, 100);
            int playerDmg = ReadIntInRange("Daño (1-100):", 1, 100);

            Player player = new Player(playerName, playerHp, playerDmg);

            List<Enemy> enemies = new List<Enemy>();
            enemies.Add(new MeleeEnemy("Goblin", 40, 10));
            enemies.Add(new RangedEnemy("Arquero", 35, 8, 3));
            enemies.Add(new MeleeEnemy("Orco", 60, 15));
            enemies.Add(new RangedEnemy("Ballestero", 50, 12, 2));

            Game game = new Game(player, enemies);
            game.Run();
        }

        private string ReadNonEmpty(string prompt)
        {
            string text = "";
            bool isValid = false;
            while (!isValid)
            {
                Console.WriteLine(prompt);
                text = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(text))
                {
                    Console.WriteLine("No puede estar vacío.");
                }
                else
                {
                    isValid = true;
                }
            }
            return text.Trim();
        }

        private int ReadIntInRange(string prompt, int min, int max)
        {
            int value = 0;
            bool isValid = false;
            while (!isValid)
            {
                Console.WriteLine(prompt);
                string s = Console.ReadLine();
                if (int.TryParse(s, out value) && value >= min && value <= max)
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Valor inválido.");
                }
            }
            return value;
        }
    }
}
