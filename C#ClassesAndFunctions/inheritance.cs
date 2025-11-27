using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance;

public class Unit
{
    public void InitUnit(int hp, int attack, string name)
    {
        this.HP = this.maxHp = hp;
        this.Attack = attack;
        this.Name = name;
    }

    public int HP;

    public int maxHp;

    public int Attack;

    public string? Name;

    public void TakeDamage(int damage)
    {
        this.HP -= damage;

        if (this.HP <= 0)
        {
            Console.WriteLine("I died");
        }
    }

    //Dokończ metodę heal tak aby leczyła, ale nie przekraczała max HP;
    // Można korzystać z min max, Math.Min, Math.Max
    public void Heal(int amount)
    {

    }

    public virtual void PrintStatus()
    {

    }
}


public class Soldier : Unit
{
    public int ArmorPower;

    public void InitSoldier(int hp, int attack, string name, int armorPower)
    {
        InitUnit(hp, attack, name);
        this.ArmorPower = armorPower;
    }

    public override void PrintStatus()
    {

    }
}
