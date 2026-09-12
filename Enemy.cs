using System;
using System.Collections.Generic;

public class Enemy : Character
{
    bool isEnemyAttacking = false;
    public Enemy(string name, int health , int xp) : base(name, health , xp)
    {
    }
}

