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

class Mammalia extends Animal {
    protected int numberBabies;

    public Mammalia(Color color, Size size, int numberBabies) {
        super(color, size);
        this.numberBabies = numberBabies;
    }

    @Override
    public void makeSound(){
        System.out.println("Mammalia makes sound moo");
    }

    @Override
    public void eat(){
        System.out.println("Mammalia eats vegetables");
    }

    public void run(){
        System.out.println("Mammalia runs");
    }

    public void MammaliaInfo() {
        System.out.println("Mammalia info:" + "Color: " + color + ", Size: " + size + ", Number of babies: " + numberBabies);
        makeSound();
        eat();
        run();
    }
}

sealed class Dog extends Mammalia permits ThaiRidgeback {
    protected boolean fierce;

    public Dog(Color color, Size size, int numberBabies, boolean fierce) {
        super(color, size, numberBabies);
        this.fierce = fierce;
    }

    @Override
    public void makeSound(){
        System.out.println("Woof! Woof!");
    }

    @Override
    public void eat(){
        System.out.println("Dog eats meat");
    }

    @Override
    public void run(){
        System.out.println("Dog runs");
    }

    public void bite(){
        System.out.println("Dog bites");
    }

    public void bark(){
        System.out.println("Dog barks");
    }

    public void DogInfo(){
        System.out.println("Dog info:" + "Color: " + color + ", Size: " + size + ", Number of babies: " + numberBabies + ", Fierce: " + fierce);
        makeSound();
        eat();
        run();
        bite();
        bark();
    }
}

non-sealed class ThaiRidgeback extends Dog {
    protected String origin;

    public ThaiRidgeback(Color color, Size size, int numberBabies, boolean fierce, String origin){
        super(color, size, numberBabies, fierce);
        this.origin = origin;
    }

    @Override
    public void makeSound(){
        System.out.println("Woof! Woof!");
    }

    @Override
    public void eat(){
        System.out.println("Thai Ridgeback eats meat");
    }

    @Override
    public void run(){
        System.out.println("Thai Ridgeback runs");
    }

    @Override
    public void bite(){
        System.out.println("Thai Ridgeback bites");
    }

    @Override
    public void bark(){
        System.out.println("Thai Ridgeback barks");
    }
    
    public void ThaiRidgebackInfo(){
        System.out.println("Thai Ridgeback info:" + "Color: " + color + ", Size: " + size + ", Number of babies: " + numberBabies + ", Fierce: " + fierce + ", Origin: " + origin);
        makeSound();
        eat();
        run();
        bite();
        bark();
    }
}

class Aves extends Animal{

    public Aves(Color color, Size size){
        super(color, size);
    }

    @Override
    public void makeSound(){
        System.out.println("Aves makes sound like a eves");
    }

    @Override
    public void eat() {
        System.out.println("Aves eats insects");
    }

    public void fly(){
        System.out.println("Aves flies");
    }

    public void AvesInfo(){
        System.out.println("Aves info:" + "Color: " + color + ", Size: " + size);
        makeSound();
        eat();
        fly();
    }
}

class Bird extends Aves {
    protected String egg;

    public Bird(Color color, Size size, String egg){
        super(color, size);
        this.egg = egg;
    }

    @Override
    public void makeSound() {
        System.out.println("Bird makes sound like a bird");
    }

    @Override
    public void eat() {
        System.out.println("Bird eats insects");
    }

    @Override
    public void fly() {
        System.out.println("Bird flies");
    }

    public void BirdInfo(){
        System.out.println("Bird info:" + "Color: " + color + ", Size: " + size + ", Egg: " + egg);
        makeSound();
        eat();
        fly();
    }
}

final class Hummingbird extends Bird {
    public Hummingbird(Color color, Size size, String egg){
        super(color, size, egg);
    }

    @Override
    public void makeSound() {
        System.out.println("Hummingbird makes sound like a hummingbird");
    }

    @Override
    public void eat() {
        System.out.println("Hummingbird eats insects");
    }

    @Override
    public void fly() {
        System.out.println("Hummingbird flies");
    }

    public void HummingbirdInfo(){
        System.out.println("Hummingbird info:" + "Color: " + color + ", Size: " + size + ", Egg: " + egg);
        makeSound();
        eat();
        fly();
    }
}

class Osteichthyes extends Animal{
    public Osteichthyes(Color color, Size size){
        super(color, size);
    }

    @Override
    public void makeSound() {
        System.out.println("Osteichthyes makes sound like a osteichthyes");
    }

    @Override
    public void eat() {
        System.out.println("Osteichthyes eats plants");
    }

    public void swimming(){
        System.out.println("Osteichthyes swimming");
    }

    public void OsteichthyesInfo(){
        System.out.println("Osteichthyes info:" + "Color: " + color + ", Size: " + size);
        makeSound();
        eat();
        swimming();
    }
}

class Fish extends Osteichthyes {
    protected String waterGroup;

    public Fish(Color color, Size size, String waterGroup){
        super(color, size);
        this.waterGroup = waterGroup;
    }

    @Override
    public void makeSound() {
        System.out.println("Fish makes sound like a fish");
    }

    @Override
    public void eat() {
        System.out.println("Fish eats plants");
    }

    @Override
    public void swimming() {
        System.out.println("Fish swimming");
    }

    public void FishInfo(){
        System.out.println("Fish info:" + "Color: " + color + ", Size: " + size + ", Water group: " + waterGroup);
        makeSound();
        eat();
        swimming();
    }
}

class Angelfish extends Fish {
    protected String location;

    public Angelfish(Color color, Size size, String waterGroup, String location){
        super(color, size, waterGroup);
        this.location = location;
    }

    @Override
    public void makeSound() {
        System.out.println("Angelfish makes sound like a angelfish");
    }

    @Override
    public void eat() {
        System.out.println("Angelfish eats plants");
    }

    @Override
    public void swimming() {
        System.out.println("Angelfish swimming");
    }

    public void AngelfishInfo(){
        System.out.println("Angelfish info:" + "Color: " + color + ", Size: " + size + ", Water group: " + waterGroup + ", Location: " + location);
        makeSound();
        eat();
        swimming();
    }
}

public class Main {
    public static void main(String[] args) {
        Mammalia mammalia = new Mammalia(Color.BLACK, Size.SMALL, 2);
        mammalia.MammaliaInfo();
        System.out.println("--------------------------------");
        Dog dog = new Dog(Color.WHITE, Size.MEDIUM, 4, true);
        dog.DogInfo();
        System.out.println("--------------------------------");
        ThaiRidgeback thaiRidgeback = new ThaiRidgeback(Color.BROWN, Size.LARGE, 1, true, "Thailand");
        thaiRidgeback.ThaiRidgebackInfo();
        System.out.println("--------------------------------");
        Aves aves = new Aves(Color.GRAY, Size.MEDIUM);
        aves.AvesInfo();
        System.out.println("--------------------------------");
        Bird bird = new Bird(Color.WHITE, Size.SMALL, "Bird");
        bird.BirdInfo();
        System.out.println("--------------------------------");
        Hummingbird hummingbird = new Hummingbird(Color.BROWN, Size.SMALL, "Bird");
        hummingbird.HummingbirdInfo();
        System.out.println("--------------------------------");
        Osteichthyes osteichthyes = new Osteichthyes(Color.BROWN, Size.LARGE);
        osteichthyes.OsteichthyesInfo();
        System.out.println("--------------------------------");
        Fish fish = new Fish(Color.DARK_BROWN, Size.MEDIUM, "Fish");
        fish.FishInfo();
        System.out.println("--------------------------------");
        Angelfish angelfish = new Angelfish(Color.WHITE, Size.SMALL, "Fish", "Angelfish");
        angelfish.AngelfishInfo();
    }
}
