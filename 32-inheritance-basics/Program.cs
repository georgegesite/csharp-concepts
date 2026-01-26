Dog dog = new Dog();
dog.Eat();

class Animal
{
    public void Eat() => Console.WriteLine("Eating");
}

class Dog : Animal
{
}
