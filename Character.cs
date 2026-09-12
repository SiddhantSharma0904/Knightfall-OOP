using System;

public abstract class Character // Abstraction
{
    public int health;
    string charcaterName;
    int Xp = 0;

    public bool isEnemyDefeated;

    public Character(string name, int hp, int xp)
    {
        charcaterName = name;
        health = hp;
        Xp = xp;

        Console.WriteLine("Character " + charcaterName + " has health " + health);
    }

    public int Gethealth()
    {
        return health;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health < 0)
        {
            health = 0;
        }
    }

    public void XP()
    {
        if (isEnemyDefeated == true)
        {
            Xp += 10;
            Console.WriteLine("You get " + Xp + " XP");
        }
    }

    public virtual void Attack(Character target, int AttackPower)
    {
        target.TakeDamage(AttackPower);

        Console.WriteLine(charcaterName + " attacked for " + AttackPower + " damage.");

        Console.WriteLine("Enemy health: " + target.Gethealth());
    }

    public virtual void heal(int healAmount)
    {
        health += healAmount;

        Console.WriteLine(charcaterName + " is healed by " + healAmount + " and now has health " + health + " HP");
    }

    public virtual void SpecialAbilty(string name, int damage)
    {
        if (Xp >= 100)
        {
            Console.WriteLine(name + " is active!! Enemy movement is slowed");

            health += 20;
        }
        else
        {
            Console.WriteLine(
                name + " is not active!! Not Enough XP"
            );
        }
    }

    public override string ToString()
    {
        return charcaterName;
    }
}