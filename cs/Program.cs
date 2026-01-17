using System;

enum Color {
    BLACK, WHITE, GRAY, BROWN, DARK_BROWN, BLACK_STRIPES, WHITE_STRIPES
}


enum Size {
    SMALL, MEDIUM, LARGE, HUGE
}

abstract class Animal {
    protected Color color;
    protected Size size;

    public Animal(Color color, Size size) {
        this.color = color;
        this.size = size;
    }

    public abstract void makeSound();
    public abstract void eat();
}

class Mammalia : Animal {
    protected int numberBabies;

    public Mammalia(Color color, Size size, int numberBabies) : base(color, size) {
        this.numberBabies = numberBabies;
    }

    public override void makeSound() {
        Console.WriteLine("Mammalia makes sound moo");
    }
    
    public override void eat() {
        Console.WriteLine("Mammalia eats vegetables");
    }

    public virtual void run() {
        Console.WriteLine("Mammalia runs");
    }

    public void MammaliaInfo() {
        Console.WriteLine("Mammalia info:" + "Color: " + color + ", Size: " + size + ", Number of babies: " + numberBabies);
        makeSound();
        eat();
        run();
    }
}

class Dog : Mammalia {
    protected bool fierce;

    public Dog(Color color, Size size, int numberBabies, bool fierce) : base(color, size, numberBabies) {
        this.fierce = fierce;
    }

    public override void makeSound() {
        Console.WriteLine("Dog makes sound woof");
    }

    public override void eat() {
        Console.WriteLine("Dog eats meat");
    }

    public virtual void bark() {
        Console.WriteLine("Dog barks");
    }
    
    public virtual void bite() {
        Console.WriteLine("Dog bites");
    }

    public void DogInfo() {
        Console.WriteLine("Dog info:" + "Color: " + color + ", Size: " + size + ", Number of babies: " + numberBabies + ", Fierce: " + fierce);
        makeSound();
        eat();
        bark();
        bite();
    }
}

class ThaiRidgeback : Dog {
    protected string origin;

    public ThaiRidgeback(Color color, Size size, int numberBabies, bool fierce, string origin) : base(color, size, numberBabies, fierce) {
        this.origin = origin;
    }

    public override void makeSound() {
        Console.WriteLine("Thai Ridgeback makes sound woof");
    }

    public override void eat() {
        Console.WriteLine("Thai Ridgeback eats meat");
    }

    public override void run() {
        Console.WriteLine("Thai Ridgeback runs");
    }

    public override void bite() {
        Console.WriteLine("Thai Ridgeback bites");
    }

    public override void bark() {
        Console.WriteLine("Thai Ridgeback barks");
    }

    public void ThaiRidgebackInfo() {
        Console.WriteLine("Thai Ridgeback info:" + "Color: " + color + ", Size: " + size + ", Number of babies: " + numberBabies + ", Fierce: " + fierce + ", Origin: " + origin);
        makeSound();
        eat();
        run();
        bite();
        bark();
    }
}

class Aves : Animal {
    public Aves(Color color, Size size) : base(color, size) {
        
    }
    
    public override void makeSound() {
        Console.WriteLine("Aves makes sound like a eves");
    }

    public override void eat() {
        Console.WriteLine("Aves eats insects");
    }

    public virtual void fly() {
        Console.WriteLine("Aves flies");
    }

    public void AvesInfo() {
        Console.WriteLine("Aves info:" + "Color: " + color + ", Size: " + size);
        makeSound();
        eat();
        fly();
    }
}

class Bird : Aves {
    protected string egg;

    public Bird(Color color, Size size, string egg) : base(color, size) {
        this.egg = egg;
    }

    public override void makeSound() {
        Console.WriteLine("Bird makes sound like a bird");
    }

    public override void eat() {
        Console.WriteLine("Bird eats insects");
    }

    public override void fly() {
        Console.WriteLine("Bird flies");
    }

    public void BirdInfo() {
        Console.WriteLine("Bird info:" + "Color: " + color + ", Size: " + size + ", Egg: " + egg);
        makeSound();
        eat();
        fly();
    }
}

class Hummingbird : Bird {
    public Hummingbird(Color color, Size size, string egg) : base(color, size, egg) {
        
    }
    
    public override void makeSound() {
        Console.WriteLine("Hummingbird makes sound like a hummingbird");
    }

    public override void eat() {
        Console.WriteLine("Hummingbird eats nectar");
    }

    public override void fly() {
        Console.WriteLine("Hummingbird flies very fast");
    }

    public void HummingbirdInfo() {
        Console.WriteLine("Hummingbird info:" + "Color: " + color + ", Size: " + size + ", Egg: " + egg);
        makeSound();
        eat();
        fly();
    }
}

class Osteichthyes : Animal {
    public Osteichthyes(Color color, Size size) : base(color, size) {
        
    }
    
    public override void makeSound() {
        Console.WriteLine("Osteichthyes makes sound like a osteichthyes");
    }

    public override void eat() {
        Console.WriteLine("Osteichthyes eats plants");
    }

    public virtual void swimming() {
        Console.WriteLine("Osteichthyes swimming");
    }

    public void OsteichthyesInfo() {
        Console.WriteLine("Osteichthyes info:" + "Color: " + color + ", Size: " + size);
        makeSound();
        eat();
        swimming();
    }
}

class Fish : Osteichthyes {
    protected string waterGroup;

    public Fish(Color color, Size size, string waterGroup) : base(color, size) {
        this.waterGroup = waterGroup;
    }

    public override void makeSound() {
        Console.WriteLine("Fish makes sound like a fish");
    }

    public override void eat() {
        Console.WriteLine("Fish eats plants");
    }

    public override void swimming() {
        Console.WriteLine("Fish swimming");
    }
    
    public void FishInfo() {
        Console.WriteLine("Fish info:" + "Color: " + color + ", Size: " + size + ", Water group: " + waterGroup);
        makeSound();
        eat();
        swimming();
    }
}

class Angelfish : Fish {
    protected string location;

    public Angelfish(Color color, Size size, string waterGroup, string location) : base(color, size, waterGroup) {
        this.location = location;
    }

    public override void makeSound() {
        Console.WriteLine("Angelfish makes sound like a angelfish");
    }

    public override void eat() {
        Console.WriteLine("Angelfish eats plants");
    }

    public override void swimming() {
        Console.WriteLine("Angelfish swimming");
    }
    
    public void AngelfishInfo() {
        Console.WriteLine("Angelfish info:" + "Color: " + color + ", Size: " + size + ", Water group: " + waterGroup + ", Location: " + location);
        makeSound();
        eat();
        swimming();
    }
}


public class Program {
        static void Main(string[] args) {
        Mammalia mammalia = new Mammalia(Color.BLACK, Size.SMALL, 2);
        mammalia.MammaliaInfo();
        Console.WriteLine("--------------------------------");
        Dog dog = new Dog(Color.WHITE, Size.MEDIUM, 4, true);
        dog.DogInfo();
        Console.WriteLine("--------------------------------");
        ThaiRidgeback thaiRidgeback = new ThaiRidgeback(Color.BROWN, Size.LARGE, 1, true, "Thailand");
        thaiRidgeback.ThaiRidgebackInfo();
        Console.WriteLine("--------------------------------");
        Aves aves = new Aves(Color.GRAY, Size.MEDIUM);
        aves.AvesInfo();
        Console.WriteLine("--------------------------------");
        Bird bird = new Bird(Color.WHITE, Size.SMALL, "Bird");
        bird.BirdInfo();
        Console.WriteLine("--------------------------------");
        Hummingbird hummingbird = new Hummingbird(Color.BROWN, Size.SMALL, "Bird");
        hummingbird.HummingbirdInfo();
        Console.WriteLine("--------------------------------");
        Osteichthyes osteichthyes = new Osteichthyes(Color.BROWN, Size.LARGE);
        osteichthyes.OsteichthyesInfo();
        Console.WriteLine("--------------------------------");
        Fish fish = new Fish(Color.DARK_BROWN, Size.MEDIUM, "Fish");
        fish.FishInfo();
        Console.WriteLine("--------------------------------");
        Angelfish angelfish = new Angelfish(Color.WHITE, Size.SMALL, "Fish", "Angelfish");
        angelfish.AngelfishInfo();
        Console.WriteLine("--------------------------------");
    }
}