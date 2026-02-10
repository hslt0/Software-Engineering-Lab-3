using Decorator;

Console.WriteLine("RPG Game Hero Creation");

// 1. Create a Warrior
Hero warrior = new Warrior("Conan");
Console.WriteLine($"Base: {warrior.GetDescription()} | Power: {warrior.GetPower()}");

// 2. Add Weapon
warrior = new Weapon(warrior);
Console.WriteLine($"Equipped: {warrior.GetDescription()} | Power: {warrior.GetPower()}");

// 3. Add Armor
warrior = new Armor(warrior);
Console.WriteLine($"Equipped: {warrior.GetDescription()} | Power: {warrior.GetPower()}");

Console.WriteLine();

// 4. Create a Mage with multiple items
Hero mage = new Mage("Gandalf");
Console.WriteLine($"Base: {mage.GetDescription()} | Power: {mage.GetPower()}");

// Add Artifact and Weapon
mage = new Artifact(mage);
mage = new Weapon(mage);
mage = new Artifact(mage);

Console.WriteLine($"Equipped: {mage.GetDescription()} | Power: {mage.GetPower()}");

Console.WriteLine();

// 5. Create a Palladin
Hero palladin = new Palladin("Uther");
// Add full set
palladin = new Armor(palladin);
palladin = new Weapon(palladin);
palladin = new Artifact(palladin);

Console.WriteLine($"Equipped: {palladin.GetDescription()} | Power: {palladin.GetPower()}");