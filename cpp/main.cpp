#include <iostream>
#include <string>

using namespace std;

enum Color {
    BLACK, WHITE, GRAY, BROWN, DARK_BROWN, BLACK_STRIPES, WHITE_STRIPES
};

enum Size {
    SMALL, MEDIUM, LARGE, HUGE
};

class Animal {
    protected: Color color;
    protected: Size size;
    public:
    Animal(Color color, Size size): color(color), size(size) {
        this->color = color;
        this->size = size;
    }

    virtual void makeSound() = 0;
    virtual void eat() = 0;
};

class Mammalia : public Animal {
    protected: int numberBabies;
    public:
    Mammalia(Color color, Size size, int numberBabies) : Animal(color, size) {
        this->numberBabies = numberBabies;
    }
    virtual void makeSound() {
        cout << "Mammalia makes sound moo" << endl;
    }

    virtual void eat() {
        cout << "Mammalia eats vegetables" << endl;
    }

    virtual void run() {
        cout << "Mammalia runs" << endl;
    }

    void mammaliaInfo() {
        cout << "Mammalia info: Color: " << color << ", Size: " << size << ", Number of babies: " << numberBabies << endl;
        makeSound();
        eat();
        run();
    }
};

class Dog : public Mammalia {
    protected: bool fierce;
    public:
    Dog(Color color, Size size, int numberBabies, bool fierce) : Mammalia(color, size, numberBabies) {
        this->fierce = fierce;
    }
    virtual void makeSound() {
        cout << "Dog makes sound woof" << endl;
    }
    virtual void eat() {
        cout << "Dog eats meat" << endl;
    }

    virtual void bark() {
        cout << "Dog barks" << endl;
    }
    virtual void bite() {
        cout << "Dog bites" << endl;
    }

    void dogInfo() {
        cout << "Dog info: Color: " << color << ", Size: " << size << ", Number of babies: " << numberBabies << ", Fierce: " << fierce << endl;
        makeSound();
        eat();
        bark();
        bite();
    }
};

class ThaiRidgeback : public Dog {
    protected: string origin;
    public:
    ThaiRidgeback(Color color, Size size, int numberBabies, bool fierce, string origin) : Dog(color, size, numberBabies, fierce) {
        this->origin = origin;
    }
    virtual void makeSound() {
        cout << "Thai Ridgeback makes sound woof" << endl;
    }
    virtual void eat() {
        cout << "Thai Ridgeback eats meat" << endl;
    }
    virtual void run() {
        cout << "Thai Ridgeback runs" << endl;
    }
    virtual void bite() {
        cout << "Thai Ridgeback bites" << endl;
    }
    virtual void bark() {
        cout << "Thai Ridgeback barks" << endl;
    }
    void thaiRidgebackInfo() {
        cout << "Thai Ridgeback info: Color: " << color << ", Size: " << size << ", Number of babies: " << numberBabies << ", Fierce: " << fierce << ", Origin: " << origin << endl;
        makeSound();
        eat();
        run();
        bite();
        bark();
    }
};

class Aves : public Animal {
    public:
    Aves(Color color, Size size) : Animal(color, size) {
    }
    virtual void makeSound() {
        cout << "Aves makes sound like a eves" << endl;
    }
    virtual void eat() {
        cout << "Aves eats insects" << endl;
    }
    virtual void fly() {
        cout << "Aves flies" << endl;
    }
    void avesInfo() {
        cout << "Aves info: Color: " << color << ", Size: " << size << endl;
        makeSound();
        eat();
        fly();
    }
};

class Bird : public Aves {
    protected: string egg;
    public:
    Bird(Color color, Size size, string egg) : Aves(color, size) {
        this->egg = egg;
    }

    virtual void makeSound() {
        cout << "Bird makes sound like a bird" << endl;
    }

    virtual void eat() {
        cout << "Bird eats insects" << endl;
    }

    virtual void fly() {
        cout << "Bird flies" << endl;
    }   
    
    void birdInfo() {
        cout << "Bird info: Color: " << color << ", Size: " << size << ", Egg: " << egg << endl;
        makeSound();
        eat();
        fly();
    }
};

class Hummingbird : public Bird {
    public:
    Hummingbird(Color color, Size size, string egg) : Bird(color, size, egg) {
    }
    virtual void makeSound() {
        cout << "Hummingbird makes sound like a hummingbird" << endl;
    }
    virtual void eat() {
        cout << "Hummingbird eats nectar" << endl;
    }
    virtual void fly() {
        cout << "Hummingbird flies very fast" << endl;
    }

    void hummingbirdInfo() {
        cout << "Hummingbird info: Color: " << color << ", Size: " << size << ", Egg: " << egg << endl;
        makeSound();
        eat();
        fly();
    }
};

class Osteichthyes : public Animal {
    public:
    Osteichthyes(Color color, Size size) : Animal(color, size) {
    }
    virtual void makeSound() {
        cout << "Osteichthyes makes sound like a osteichthyes" << endl;
    }
    virtual void eat() {
        cout << "Osteichthyes eats plants" << endl;
    }
    virtual void swimming() {
        cout << "Osteichthyes swimming" << endl;
    }

    void osteichthyesInfo() {
        cout << "Osteichthyes info: Color: " << color << ", Size: " << size << endl;
        makeSound();
        eat();
        swimming();
    }
};

class Fish : public Osteichthyes {
    protected: string waterGroup;
    public:
    Fish(Color color, Size size, string waterGroup) : Osteichthyes(color, size) {
        this->waterGroup = waterGroup;
    }
    virtual void makeSound() {
        cout << "Fish makes sound like a fish" << endl;
    }
    virtual void eat() {
        cout << "Fish eats plants" << endl;
    }
    virtual void swimming() {
        cout << "Fish swimming" << endl;
    }

    void fishInfo() {
        cout << "Fish info: Color: " << color << ", Size: " << size << ", Water group: " << waterGroup << endl;
        makeSound();
        eat();
        swimming();
    }
};

class Angelfish : public Fish {
    protected: string location;
    public:
    Angelfish(Color color, Size size, string waterGroup, string location) : Fish(color, size, waterGroup) {
        this->location = location;
    }   
    virtual void makeSound() {
        cout << "Angelfish makes sound like a angelfish" << endl;
    }
    virtual void eat() {
        cout << "Angelfish eats plants" << endl;
    }
    virtual void swimming() {
        cout << "Angelfish swimming" << endl;
    }

    void angelfishInfo() {
        cout << "Angelfish info: Color: " << color << ", Size: " << size << ", Water group: " << waterGroup << ", Location: " << location << endl;
        makeSound();
        eat();
        swimming();
    }
};


int main() {
    Mammalia mammalia(BLACK, SMALL, 2);
    mammalia.mammaliaInfo();
    cout << "------------------------" << endl;
    Dog dog(WHITE, MEDIUM, 4, true);
    dog.dogInfo();
    cout << "------------------------" << endl;
    ThaiRidgeback thai(BROWN, LARGE, 1, true, "Thailand");
    thai.thaiRidgebackInfo();
    cout << "------------------------" << endl;
    Aves aves(GRAY, MEDIUM);
    aves.avesInfo();
    cout << "------------------------" << endl;
    Bird bird(WHITE, SMALL, "Bird");
    bird.birdInfo();
    cout << "------------------------" << endl;
    Hummingbird humming(GRAY, SMALL, "White egg");
    humming.hummingbirdInfo();
    cout << "------------------------" << endl;
    Osteichthyes osteichthyes(BROWN, LARGE);
    osteichthyes.osteichthyesInfo();
    cout << "------------------------" << endl;
    Fish fish(DARK_BROWN, MEDIUM, "Freshwater");
    fish.fishInfo();
    cout << "------------------------" << endl;
    Angelfish angel(WHITE, SMALL, "Freshwater", "Amazon");
    angel.angelfishInfo();
    return 0;
}
