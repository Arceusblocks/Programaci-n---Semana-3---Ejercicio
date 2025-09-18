using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3Semana3
{
    internal class RangedEnemy : Enemy
    {
        private int bullets;

        public RangedEnemy(string name, int hp, int damage, int bullets) : base(name, hp, damage)
        {
            this.bullets = bullets;
        }

        public int BulletsLeft()
        {
            return bullets;
        }

        public void TakeTurn(Player player)
        {
            if (!IsAlive())
            {
                Console.WriteLine(name + " no puede actuar.");
                return;
            }

            if (bullets <= 0)
            {
                Console.WriteLine(name + " no tiene balas y pasa el turno.");
                return;
            }

            bullets = bullets - 1;
            Console.WriteLine(name + " dispara (balas: " + bullets + ") y causa " + damage + " de daño.");
            player.ReceiveDamage(damage);
        }
    }
}
