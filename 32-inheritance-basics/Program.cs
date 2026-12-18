// Dog inherits from Animal. A Dog is an Animal, so it can use the public Eat method declared on
// Animal without defining Eat again.

Dog dog = new Dog();
dog.Eat();

class Animal
{
    public void Eat() => Console.WriteLine("Eating");
}

class Dog : Animal
{
}
