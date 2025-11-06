using System;
using System.Collections.Generic;
using XLabDiablo.Enemies;
using XLabDiablo.HealthSystem;

namespace XLabDiablo
{               

    public static class Program
    {
        private static void Main(string[] args)
        {
            var monsters = new List<Monster>();

            Console.WriteLine("Welcome to XLab Diablo\n");

            while (true)
            {
                Console.WriteLine("Choose option:");
                Console.WriteLine("1. Add Skillet (monster)");
                Console.WriteLine("2. Take Damage to the first monster");
                Console.WriteLine("3. Upgrade the first monster (adds MissEffect + LeatherArmor)");
                Console.WriteLine("3b. Try to add Iron Armor to the first monster");
                Console.WriteLine("4. Show first monster info");
                Console.WriteLine("5. Exit");

                Console.Write("Enter your choice: ");
                var input = ReadInput();

                Console.Clear();

                if (input is "1")
                {
                    AddSkillet(monsters);
                }
                else if (input is "2")
                {
                    if (monsters.Count == 0)
                    {
                        Console.WriteLine("No monsters yet. Add one first.");
                    }
                    else
                    {
                        TakeDamageToMonster(monsters[0]);
                    }
                }
                else if (input is "3")
                {
                    if (monsters.Count == 0)
                        Console.WriteLine("No monsters yet. Add one first.");
                    else
                        UpgradeMonster(monsters[0]);
                }
                else if (input is "3b")
                {
                    if (monsters.Count == 0)
                        Console.WriteLine("No monsters yet. Add one first.");
                    else
                        TryAddIronArmor(monsters[0]);
                }
                else if (input is "4")
                {
                    if (monsters.Count == 0)
                        Console.WriteLine("No monsters yet. Add one first.");
                    else
                        Console.WriteLine(monsters[0].ToString());
                }
                else if (input is "5")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Unknown option.");
                }

                Console.WriteLine();
            }
        }

        private static void AddSkillet(List<Monster> monsters) =>
            monsters.Add(new Skillet(100, $"Monster {monsters.Count + 1}"));

        private static void TakeDamageToMonster(Monster monster)
        {
            Console.Write("Enter damage: ");
            var input = ReadInput();

            if (int.TryParse(input, out var damage))
            {
                var oldHp = monster.Hp;
                monster.TakeDamage(damage);
                var newHp = monster.Hp;

                Console.WriteLine($"{monster.Name} took {damage}. Hp: {oldHp} -> {newHp}");
            }
            else
            {
                Console.WriteLine($"Invalid damage {input}");
            }
        }

        private static void UpgradeMonster(Monster monster)
        {
            try
            {
                var health = monster.HealthComponent;
                health = new MissEffectHealth(25, health);     
                health = new LeatherArmorHealth(health);      
                monster.HealthComponent = health;
                Console.WriteLine("Upgraded: added MissEffect(25%) and LeatherArmor.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to upgrade: {ex.Message}");
            }
        }

        private static void TryAddIronArmor(Monster monster)
        {
            try
            {
                var health = monster.HealthComponent;
                health = new IronArmorHealth(health); 
                monster.HealthComponent = health;
                Console.WriteLine("Added IronArmor.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to add IronArmor: {ex.Message}");
            }
        }

        private static string ReadInput() =>
            Console.ReadLine()?.Trim().ToLower() ?? string.Empty;
    }
}
