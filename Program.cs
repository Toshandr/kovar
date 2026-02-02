//exc1
object[] objects = new string[10];
objects[0] = "Hello";
objects[1] = 42; // Что произойдет здесь?  
//Ковариантность пройдёт, так как по иерархии object -> string, но будет ошибка
//System.ArrayTypeMismatchException: Attempted to access an element as a type incompatible with the array.
Console.WriteLine(objects[1]);



//exc2
interface IAnimal { void Speak(); }
class Dog : IAnimal { 
    public void Speak() => Console.WriteLine("Woof");
}
class Cat : IAnimal { 
    public void Speak() => Console.WriteLine("Meow"); 
}
//Этот код спокойно скомпилируется 
//Создастся интерефейс IAnimal с абстрактным методом Speak, после чего создадутся его наследникии со своими методами

//exc2.1
IEnumerable<IAnimal> animals = new List<Dog> { new Dog(), new Dog() }.Cast<IAnimal>();//ошибка только из за того что оформляю всё в одном файле

foreach (var animal in animals)
{
    animal.Speak();
}
//exc3
class Vehicle { }
class Car : Vehicle { }

Action<Vehicle> repairVehicle = v => Console.WriteLine($"Repairing {v.GetType().Name}");

//Задача: объясните, почему это работает
Action<Car> repairCar = repairVehicle;
repairCar(new Car()); //это работает потому Vehicle может работать с любыми его производными классами в нашем случае Car. Поэтому всё что работает в Vehicle, будет работать и с Car


//exc 4
interface IProducer<out T>
{
    T Produce();
}

class Fruit { }
class Apple : Fruit { }

class AppleProducer : IProducer<Apple>
{
    public Apple Produce() => new Apple();
}

// Код работает благодаря ковариации
IProducer<Fruit> fruitProducer = new AppleProducer();
Fruit fruit = fruitProducer.Produce();
Console.WriteLine(fruit); // Выведет название типа 


//exc5
interface IComparer<in T>
{
    int Compare(T x, T y);
}

class AnimalComparer : IComparer<Animal>
{
    public int Compare(Animal x, Animal y) => x.Name.CompareTo(y.Name);
}

class Animal { public string Name { get; set; } }
class Dog : Animal { }

var comparer = new AnimalComparer();
dogs.Sort(comparer); // Работает благодаря контравариантности

//exc6

Func<Vehicle, string> vehicleToString = v => $"Vehicle: {v.GetType().Name}";
Func<Car, object> carToObject = vehicleToString; 

Car car = new Car();
object result = carToObject(car); // "Vehicle: Car"

//exc7
Task<Animal> GetAnimalAsync()
{
    return Task.Run<Dog>(() => new Dog());
}

async Task Test()
{
    Animal animal = await GetAnimalAsync();
}

//абстракция Task<T> позволяет такое преобразование благодаря тому, что Task<T> является оберткой, а не контейнером

//exc8
interface IReadOnlyContainer<out T>
{
    T GetItem();
}

interface IWriteOnlyContainer<in T>
{
    void AddItem(T item);
}

interface IContainer<T> : IReadOnlyContainer<T>, IWriteOnlyContainer<T>
{
}
