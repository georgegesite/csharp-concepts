// Polymorphism lets code call the same virtual method through a common base type and get behavior
// specific to the object. The variable is declared as Animal, but the object is a Cat, so
// MakeSound prints "Meow!".

Animal cat = new Cat();
cat.MakeSound();

class Animal
{
    public virtual void MakeSound() => Console.WriteLine("Sound");
}

class Cat : Animal
{
    public override void MakeSound() => Console.WriteLine("Meow!");
}
