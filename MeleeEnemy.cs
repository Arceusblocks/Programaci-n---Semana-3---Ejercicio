using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3Semana3
{
    internal class MeleeEnemy : Enemy
    {
        public MeleeEnemy(string name, int hp, int damage) : base(name, hp, damage)
        {
        }

        public void TakeTurn(Player player)
        {
            if (!IsAlive())
            {
                Console.WriteLine(name + " no puede actuar.");
                return;
            }
            Console.WriteLine(name + " ataca y causa " + damage + " de daño.");
            player.ReceiveDamage(damage);
        }
    }
}
