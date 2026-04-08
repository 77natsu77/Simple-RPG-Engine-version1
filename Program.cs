using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG_Engine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player newPLayer = new Player("Player 1", 100.0, 15.0);
            Enemy newenemy = new Enemy("Mob 1", 50.0, 10.0);
            Battle newBattle = new Battle(newPLayer, newenemy);
        }
    }

    abstract class Character
    {
        public string Name { get; protected set; }
        public bool IsAlive { get; protected set; } = true;
        public double Health { get; protected set; }
        protected double Strength;
        protected static Random rand = new Random();

        public Character(string Name, double Health, double Strength)
        {
            this.Name = Name;
            this.Health = Health;
            this.Strength = Strength;
        }

        public void TakeDamage(double amount)
        {
            Health -= amount;
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
            }
        }

        public virtual void AttackCharacter(Character target)
        {
            target.TakeDamage(Strength);
        }
    }

    class Player : Character
    {
        public Player(string Name, double Health, double Strength) : base(Name, Health, Strength) { }

        public override string ToString()
        {
            return $"Name: {Name} | Health: {Health:F1} | IsAlive: {IsAlive} | Strength: {Strength}";
        }

        public override void AttackCharacter(Character target)
        {
            int menu = 1;
            int HitChance = rand.Next(1, 101);

            Console.WriteLine("\n1. Light attack (High Accuracy)");
            Console.WriteLine("2. Heavy attack (High Damage)");

            if (!int.TryParse(Console.ReadLine(), out int response))
            {
                Console.WriteLine("Invalid input. Value set to 1.");
            }
            else
            {
                menu = response;
            }

            switch (menu)
            {
                case 1:
                    if (HitChance < 95)
                    {
                        double damage = Strength;
                        Console.WriteLine($"{Name} lands a quick strike for {damage} damage!");
                        target.TakeDamage(damage);
                    }
                    else Console.WriteLine($"{Name} missed!");
                    break;
                case 2:
                    if (HitChance < 40)
                    {
                        double damage = Strength * 2.5;
                        Console.WriteLine($"{Name} CRUSHES the enemy for {damage} damage!");
                        target.TakeDamage(damage);
                    }
                    else Console.WriteLine($"{Name} swung wide and missed!");
                    break;
                default:
                    Console.WriteLine("Option not recognized.");
                    break;
            }
        }
    }

    class Enemy : Character
    {
        public Enemy(string Name, double Health, double Strength) : base(Name, Health, Strength) { }

        public override void AttackCharacter(Character target)
        {
            double variance = rand.Next(80, 121) / 100.0;
            double damage = Math.Round(Strength * variance, 1);
            Console.WriteLine($"{Name} attacks for {damage} damage!");
            target.TakeDamage(damage);
        }

        public override string ToString()
        {
            return $"Name: {Name} | Health: {Health:F1} | IsAlive: {IsAlive} | Strength: {Strength}";
        }
    }

    class Battle
    {
        private Player _player;
        private Enemy _enemy;

        public Battle(Player player, Enemy enemy)
        {
            _player = player;
            _enemy = enemy;
            StartFight();
        }

        public void StartFight()
        {
            Console.WriteLine($"--- BATTLE START: {_player.Name} vs {_enemy.Name} ---");

            while (_player.IsAlive && _enemy.IsAlive)
            {
                _player.AttackCharacter(_enemy);
                if (!_enemy.IsAlive) break;

                _enemy.AttackCharacter(_player);

                Console.WriteLine($"\nSTATUS: {_player.Name}: {_player.Health:F1} HP | {_enemy.Name}: {_enemy.Health:F1} HP");
                Console.WriteLine("Press Enter for next round...");
                Console.ReadLine();
            }

            string winner = _player.IsAlive ? _player.Name : _enemy.Name;
            Console.WriteLine($"\n--- GAME OVER! {winner} is the victor! ---");
        }
    }
}