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
