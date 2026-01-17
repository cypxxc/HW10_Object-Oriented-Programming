from enum import Enum

class Color(Enum):
    BLACK = "BLACK"
    WHITE = "WHITE"
    GRAY = "GRAY"
    BROWN = "BROWN"
    DARK_BROWN = "DARK_BROWN"
    BLACK_STRIPES = "BLACK_STRIPES"
    WHITE_STRIPES = "WHITE_STRIPES"

class Size(Enum):
    SMALL = "SMALL"
    MEDIUM = "MEDIUM"
    LARGE = "LARGE"
    HUGE = "HUGE"
    
class Animal:
    def __init__(self, color: Color, size: Size):
        self.color = color
        self.size = size

    def make_sound(self):
        pass

    def eat(self):
        pass

class Mammalia(Animal):
    def __init__(self, color: Color, size: Size, number_babies: int):
        super().__init__(color, size)
        self.number_babies = number_babies

    def make_sound(self):
        print("Mammalia makes sound moo")

    def eat(self):
        print("Mammalia eats vegetables")

    def run(self):
        print("Mammalia runs")

    def mammaliainfo(self):
        print(f"Mammalia info: Color: {self.color}, Size: {self.size}, Number of babies: {self.number_babies}")
        self.make_sound()
        self.eat()
        self.run()
        
class Dog(Mammalia):
    def __init__(self, color: Color, size: Size, number_babies: int, fierce: bool):
        super().__init__(color, size, number_babies)
        self.fierce = fierce

    def make_sound(self):
        print("Woof! Woof!")

    def eat(self):
        print("Dog eats meat")

    def run(self):
        print("Dog runs")

    def doginfo(self):
        print(f"Dog info: Color: {self.color}, Size: {self.size}, Number of babies: {self.number_babies}, Fierce: {self.fierce}")
        self.make_sound()
        self.eat()
        self.run()
        
class ThaiRidgeback(Dog):
    def __init__(self, color: Color, size: Size, number_babies: int, fierce: bool, origin: str):
        super().__init__(color, size, number_babies, fierce)
        self.origin = origin

    def make_sound(self):
        print("Woof! Woof!")

    def eat(self):
        print("Thai Ridgeback eats meat")

    def run(self):
        print("Thai Ridgeback runs")

    def thairidgeback_info(self):
        print(f"Thai Ridgeback info: Color: {self.color}, Size: {self.size}, Number of babies: {self.number_babies}, Fierce: {self.fierce}, Origin: {self.origin}")
        self.make_sound()
        self.eat()
        self.run()
        
class Aves(Animal):
    def __init__(self, color: Color, size: Size):
        super().__init__(color, size)

    def make_sound(self):
        print("Aves makes sound like a eves")

    def eat(self):
        print("Aves eats insects")

    def fly(self):
        print("Aves flies")

    def avesinfo(self):
        print(f"Aves info: Color: {self.color}, Size: {self.size}")
        self.make_sound()
        self.eat()
        self.fly()
        
class Bird(Aves):
    def __init__(self, color: Color, size: Size, egg: str):
        super().__init__(color, size)
        self.egg = egg

    def make_sound(self):
        print("Bird makes sound like a bird")

    def eat(self):
        print("Bird eats insects")

    def birdinfo(self):
        print(f"Bird info: Color: {self.color}, Size: {self.size}, Egg: {self.egg}")
        self.make_sound()
        self.eat()
        self.fly()

class Hummingbird(Bird):
    def __init__(self, color: Color, size: Size, egg: str):
        super().__init__(color, size, egg)

    def make_sound(self):
        print("Hummingbird makes sound like a hummingbird")

    def eat(self):
        print("Hummingbird eats nectar")

    def fly(self):
        print("Hummingbird flies very fast")

    def hummingbirdinfo(self):
        print(f"Hummingbird info: Color: {self.color}, Size: {self.size}, Egg: {self.egg}")
        
class Osteichthyes(Animal):
    def __init__(self, color: Color, size: Size):
        super().__init__(color, size)

    def make_sound(self):
        print("Osteichthyes makes sound like a osteichthyes")

    def eat(self):
        print("Osteichthyes eats plants")

    def swimming(self):
        print("Osteichthyes swimming")

    def osteichthyesinfo(self):
        print(f"Osteichthyes info: Color: {self.color}, Size: {self.size}")
        
class Fish(Osteichthyes):
    def __init__(self, color: Color, size: Size, water_group: str):
        super().__init__(color, size)
        self.water_group = water_group

    def make_sound(self):
        print("Fish makes sound like a fish")

    def eat(self):
        print("Fish eats plants")

    def swimming(self):
        print("Fish swimming")

    def fishinfo(self):
        print(f"Fish info: Color: {self.color}, Size: {self.size}, Water group: {self.water_group}")
        self.make_sound()
        self.eat()
        self.swimming()

class Angelfish(Fish):
    def __init__(self, color: Color, size: Size, water_group: str, location: str):
        super().__init__(color, size, water_group)
        self.location = location

    def make_sound(self):
        print("Angelfish makes sound like a angelfish")

    def eat(self):
        print("Angelfish eats plants")

    def swimming(self):
        print("Angelfish swimming")

    def angelfishinfo(self):
        print(f"Angelfish info: Color: {self.color}, Size: {self.size}, Water group: {self.water_group}, Location: {self.location}")
        self.make_sound()
        self.eat()
        self.swimming()


mammalia = Mammalia(Color.BLACK, Size.SMALL, 2)
mammalia.mammaliainfo()
print("--------------------------------")
dog = Dog(Color.WHITE, Size.MEDIUM, 4, True)
dog.doginfo()
print("--------------------------------")
thai_ridgeback = ThaiRidgeback(Color.BROWN, Size.LARGE, 1, True, "Thailand")
thai_ridgeback.thairidgeback_info()
print("--------------------------------")
aves = Aves(Color.GRAY, Size.MEDIUM)
aves.avesinfo()
print("--------------------------------")
bird = Bird(Color.WHITE, Size.SMALL, "Bird")
bird.birdinfo()
print("--------------------------------")
hummingbird = Hummingbird(Color.BROWN, Size.SMALL, "Bird")
hummingbird.hummingbirdinfo()
print("--------------------------------")
osteichthyes = Osteichthyes(Color.BROWN, Size.LARGE)
osteichthyes.osteichthyesinfo()
print("--------------------------------")
fish = Fish(Color.DARK_BROWN, Size.MEDIUM, "Fish")
fish.fishinfo()
print("--------------------------------")
angelfish = Angelfish(Color.WHITE, Size.SMALL, "Fish", "Angelfish")
angelfish.angelfishinfo()
