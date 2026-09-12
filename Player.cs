using System;
using System.Collections.Generic;
using System.Xml.XPath;
public class Player : Character
{ 
    
   
    public Player(string name, int health , int xp) : base(name, health ,xp)
    {
    }
}


public  class Weapon
{
    public Weapon(string name, int damage)
    {

    }
}


public abstract class Sword : Weapon
{
    public Sword(string name, int damage) : base(name, damage)
    {
        name = "Katana";
        damage = 50;

        Console.WriteLine(name + "gives damage of" + damage);
    }

    public abstract class ThrowingKnife : Weapon
    {
        public ThrowingKnife(string name, int damage) : base(name, damage)
        {
            name = "Kunai";
            damage = 20;

            Console.WriteLine(name + "has damage of" + damage);
        }
    }
}

   