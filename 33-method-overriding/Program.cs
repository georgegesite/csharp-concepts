// An override changes how a derived object responds to an inherited virtual method. Dog.MakeSound
// runs for a Dog object, including when the reference is held in a variable of type Animal.
Dog dog = new Dog();
dog.MakeSound();

class Animal
{
    // virtual gives derived classes a default implementation they can replace.
    public virtual void MakeSound() => Console.WriteLine("Sound");
}

class Dog : Animal
{
    // override supplies Dog's implementation of the inherited method.
    public override void MakeSound() => Console.WriteLine("Woof!");
}
