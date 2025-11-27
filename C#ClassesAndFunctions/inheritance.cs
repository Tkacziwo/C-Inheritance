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
        this.HP += amount;

        if (this.HP >= maxHp)
        {
            this.HP = maxHp;
        }
    }

    public virtual void PrintStatus()
    {
        string status = $"HP: {HP}, Attack: {Attack}, Name: {Name}";
        Console.WriteLine(status);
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
        string status = $"HP: {HP}, Attack: {Attack}, Name: {Name}, Armor: {ArmorPower}";
        Console.WriteLine(status);
    }
}

public class Mage : Unit
{
    public int mana;

    List<Spell> spells = [];

    public void InitMage(int hp, int attack, string name, int mana, List<Spell> spells)
    {
        InitUnit(hp, attack, name);
        this.mana = mana;
        this.spells = spells;
    }
}

public enum Spells
{
    Fireball,
    Heal,
}

public class Spell
{
    public Spells name;

    public int cost;

    public int effect;
}

public class UnitHandler()
{
    public void WhatIsThisUnit(Unit unit)
    {
        if(unit is Soldier soldier)
        {
            Console.WriteLine("Im a soldier");
            Console.WriteLine("Armor" + soldier.ArmorPower);
        }
        else if(unit is Mage mage)
        {
            Console.WriteLine("Im a mage");
            Console.WriteLine("Mana" + mage.mana);
        }
    }
}