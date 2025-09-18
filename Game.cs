using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3Semana3
{
    internal class Game
    {
        private List<Enemy> enemies;
        private Player player;
        private int enemyIndex;

        public Game(Player player, List<Enemy> enemies)
        {
            this.player = player;
            this.enemies = enemies;
            this.enemyIndex = -1;
        }

        public void Run()
        {
            while (true)
            {
                if (AllEnemiesDead())
                {
                    Console.WriteLine("Victoria: no quedan enemigos.");
                    break;
                }
                if (!player.IsAlive())
                {
                    Console.WriteLine("Derrota: te quedaste sin vida.");
                    break;
                }

                ShowStatus();
                int targetIndex = AskEnemyIndex();
                if (targetIndex >= 0 && targetIndex < enemies.Count)
                {
                    Enemy target = enemies[targetIndex];
                    if (target.IsAlive())
                    {
                        int dmg = player.GetDamage();
                        Console.WriteLine(player.Name + " ataca a " + target.Name + " por " + dmg + " de daño.");
                        target.ReceiveDamage(dmg);
                        if (!target.IsAlive())
                        {
                            Console.WriteLine(target.Name + " ha sido derrotado.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ese enemigo ya está muerto.");
                    }
                }

                Enemy acting = NextAliveEnemy();
                if (acting != null)
                {
                    MeleeEnemy me = acting as MeleeEnemy;
                    if (me != null)
                    {
                        me.TakeTurn(player);
                    }
                    else
                    {
                        RangedEnemy re = acting as RangedEnemy;
                        if (re != null)
                        {
                            re.TakeTurn(player);
                        }
                    }
                }
            }
        }

        private void ShowStatus()
        {
            Console.WriteLine();
            Console.WriteLine("Estado:");
            Console.WriteLine("Jugador: " + player.Name + " | HP: " + player.HP);
            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy e = enemies[i];
                string extra = "";
                RangedEnemy r = e as RangedEnemy;
                if (r != null) extra = " | Balas: " + r.BulletsLeft();
                Console.WriteLine(i + ". " + e.Name + " | HP: " + e.HP + " | Vivo: " + e.IsAlive() + extra);
            }
        }

        private int AskEnemyIndex()
        {
            Console.WriteLine("Elige el índice del enemigo a atacar (o s para saltar):");
            string s = Console.ReadLine();
            if (s == null) return -1;
            s = s.Trim().ToLower();
            if (s == "s") return -1;
            int idx = -1;
            int.TryParse(s, out idx);
            return idx;
        }

        private Enemy NextAliveEnemy()
        {
            if (AllEnemiesDead()) return null;
            for (int k = 0; k < enemies.Count; k++)
            {
                enemyIndex = (enemyIndex + 1) % enemies.Count;
                if (enemies[enemyIndex].IsAlive())
                {
                    return enemies[enemyIndex];
                }
            }
            return null;
        }

        private bool AllEnemiesDead()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].IsAlive()) return false;
            }
            return true;
        }
    }
}
