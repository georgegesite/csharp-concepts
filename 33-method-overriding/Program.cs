Dog dog = new Dog();
dog.MakeSound();

class Animal
{
    public virtual void MakeSound() => Console.WriteLine("Sound");
}

class Dog : Animal
{
    public override void MakeSound() => Console.WriteLine("Woof!");
}
