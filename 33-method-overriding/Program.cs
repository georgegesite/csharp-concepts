Dog dog = new Dog();
// Prints "Woof!" because the object is a Dog, even if the variable is typed as Animal.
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
