using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3Semana3
{
    internal class Character
    {
        protected string name;
        protected int hp;
        protected int damage;

        public string Name
        {
            get { return name; }
        }

        public int HP
        {
            get { return hp; }
        }

        public Character(string name, int hp, int damage)
        {
            this.name = name;
            this.hp = hp;
            this.damage = damage;
        }

        public bool IsAlive()
        {
            return hp > 0;
        }

        public void ReceiveDamage(int amount)
        {
            if (amount < 0) amount = 0;
            hp = hp - amount;
            if (hp < 0) hp = 0;
        }

        public int GetDamage()
        {
            if (IsAlive()) return damage;
            return 0;
        }
    }
}
