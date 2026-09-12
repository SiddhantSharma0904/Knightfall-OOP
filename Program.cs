using System;
using System.Collections.Generic;

public class Program
{
    static void Main(string[] args)
    {
        Program game = new Program();

        bool gameRunning = true;

        while (gameRunning)
        {
            Console.WriteLine("===== MAIN MENU =====");
            Console.WriteLine("\n1. Play");
            Console.WriteLine("2. Options");
            Console.WriteLine("3. Exit");
            Console.WriteLine("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    game.Battle();
                    break;

                case "2":
                    game.Options();
                    break;

                case "3":
                    gameRunning = false;
                    Console.WriteLine("Exiting game...");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine();
        }
    }

    public void Battle()
    {
        bool gameRunning = true;

        if (gameRunning)
        {
            RunBattle();
        }
    }

    public void RunBattle()
    {
        bool isBattleStarted = true;

        Player player = new Player("Knight", 100, 100);
        Enemy Krayon = new Enemy("Krayon", 70, 0);
        Weapon Katana = new Weapon("Katana", 40);

        Console.WriteLine("New Enemy has appeared: " + Krayon);

        if (isBattleStarted)
        {
            // PLAYER TURN
            if (player.health > 0)
            {
                player.Attack(Krayon, 40);
                Console.WriteLine(Krayon + "Attacked with " + Katana + " Katana");

                player.SpecialAbilty("IncreasedDamage", 10);
                

                if (Krayon.health <= 0)
                {
                    Krayon.isEnemyDefeated = true;

                    Console.WriteLine("Enemy is defeated");

                    player.XP();

                    Console.WriteLine(
                        Krayon + " Battle has ended. Krayon is DEAD!!!"
                    );

                    return;
                }
            }

            // ENEMY TURN
            if (Krayon.health > 0)
            {
                Krayon.Attack(player, 20);

                if (player.health <= 0)
                {
                    Console.WriteLine("Player is defeated");
                    return;
                }
            }
        }
    }

    public void Options()
    {
        Console.WriteLine("===== OPTIONS =====");
        Console.WriteLine("Options menu is currently unavailable. PURCHASE ULTIMATE ADDITION TO SEE OPTIONS :)");
    }
}