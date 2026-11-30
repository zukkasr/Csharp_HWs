class Program
{
    static void Main()
    {
        Weapon gun = new Weapon();

        gun.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(gun.Attack(10));
        
        gun.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(gun.Attack(10));
    }
}