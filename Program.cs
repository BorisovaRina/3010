using System;
using System.Collections.Generic;

namespace ConsoleApp4
{

    // Задание 1
    public class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Животное издает звук");
        }
    }

    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Мяу!");
        }
    }

    // Задание 2
    public class Vehicle
    {
        public virtual void Drive()
        {
            Console.WriteLine("Транспорт едет");
        }
    }

    public class Car : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("Машина едет по дороге");
        }
    }

    public class Bus : Vehicle
    {
        public override void Drive()
        {
            Console.WriteLine("Автобус везет пассажиров");
        }
    }

    // Задание 3
    public class Shape
    {
        public virtual double GetArea()
        {
            return 0;
        }
    }

    public class Circle : Shape
    {
        public double Radius { get; set; }
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public override double GetArea()
        {
            return Width * Height;
        }
    }

    // Задание 4
    public class BaseClass4
    {
        public virtual void Display()
        {
            Console.WriteLine("Базовый класс");
        }
    }

    public class DerivedClass4 : BaseClass4
    {
        public override void Display()
        {
            Console.WriteLine("Производный класс");
        }
    }

    // Задание 5
    public class BaseClass5
    {
        public string Name { get; set; }
        public BaseClass5(string name)
        {
            Name = name;
            Console.WriteLine($"Базовый конструктор: {name}");
        }
    }

    public class DerivedClass5 : BaseClass5
    {
        public DerivedClass5(string name) : base(name)
        {
            Console.WriteLine("Производный конструктор");
        }
    }

    // Задание 6
    public class Employee
    {
        public string Name { get; set; }
        public virtual void Work()
        {
            Console.WriteLine($"{Name} работает");
        }
    }

    public class Manager : Employee
    {
        public override void Work()
        {
            Console.WriteLine($"{Name} управляет командой");
        }
    }

    public class Developer : Employee
    {
        public override void Work()
        {
            Console.WriteLine($"{Name} пишет код");
        }
    }

    // Задание 7
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class Student : Person
    {
        public string University { get; set; }
    }

    // Задание 8
    public class BaseClass8
    {
        protected string protectedField = "Защищенное поле";
    }

    public class DerivedClass8 : BaseClass8
    {
        public void ShowProtected()
        {
            Console.WriteLine($"Доступ к protected: {protectedField}");
        }
    }

    // Задание 9
    public abstract class GeometricShape
    {
        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();
    }

    public class Square : GeometricShape
    {
        public double Side { get; set; }
        public override double CalculateArea() => Side * Side;
        public override double CalculatePerimeter() => 4 * Side;
    }

    // Задание 10
    public class BaseClass10
    {
        public void CommonMethod()
        {
            Console.WriteLine("Общий метод базового класса");
        }
    }

    public class DerivedClass10 : BaseClass10
    {
        public void UseCommonMethod()
        {
            CommonMethod();
        }
    }

    // Задание 11
    public abstract class AbstractBase
    {
        public abstract void AbstractMethod();
        public virtual void VirtualMethod()
        {
            Console.WriteLine("Виртуальный метод базового класса");
        }
    }

    public class ConcreteClass : AbstractBase
    {
        public override void AbstractMethod()
        {
            Console.WriteLine("Реализация абстрактного метода");
        }
    }

    // Задание 12
    public class BaseClass12
    {
        public virtual void VirtualMethod()
        {
            Console.WriteLine("Базовая реализация");
        }
    }

    public class DerivedClass12 : BaseClass12
    {
        public override void VirtualMethod()
        {
            Console.WriteLine("Переопределенная реализация");
        }
    }

    // Задание 13
    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Гав!");
        }
    }

    public class Bird : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Чирик!");
        }
    }

    // Задание 14
    public interface IDrawable
    {
        void Draw();
    }

    public class DrawableCircle : Circle, IDrawable
    {
        public void Draw()
        {
            Console.WriteLine($"Рисуем круг радиусом {Radius}");
        }
    }

    // Задание 15
    public class GrandParent
    {
        public void GrandMethod() => Console.WriteLine("Метод прародителя");
    }

    public class Parent : GrandParent
    {
        public void ParentMethod() => Console.WriteLine("Метод родителя");
    }

    public class Child : Parent
    {
        public void ChildMethod() => Console.WriteLine("Метод ребенка");
    }

    // Задание 16
    public class ClassWithProperty
    {
        private int privateField;
        public int PublicProperty
        {
            get => privateField;
            set => privateField = value;
        }
    }

    // Задание 17
    public class BaseProtected
    {
        protected string protectedData = "Защищенные данные";
    }

    public class DerivedProtected : BaseProtected
    {
        public void ShowData()
        {
            Console.WriteLine(protectedData);
        }
    }

    // Задание 18
    internal class InternalClass
    {
        public void InternalMethod()
        {
            Console.WriteLine("Internal класс доступен только в этой сборке");
        }
    }

    // Задание 19
    public class ProtectedInternalClass
    {
        protected internal string data = "Protected internal данные";
    }

    // Задание 20
    public class PublicFieldClass
    {
        public int PublicField = 100;
    }

    // Задание 21
    public class PrivateProtection
    {
        private int secret = 42;
        public int GetSecret() => secret;
    }

    // Задание 22
    public class BaseProtectedMethod
    {
        protected void ProtectedMethod()
        {
            Console.WriteLine("Защищенный метод");
        }
    }

    public class DerivedProtectedMethod : BaseProtectedMethod
    {
        public void CallProtected()
        {
            ProtectedMethod();
        }
    }

    // Задание 23
    public class ProtectedConstructor
    {
        protected ProtectedConstructor()
        {
            Console.WriteLine("Защищенный конструктор");
        }
    }

    public class DerivedFromProtected : ProtectedConstructor
    {
        public DerivedFromProtected() : base()
        {
            Console.WriteLine("Производный класс");
        }
    }

    // Задание 24
    internal class InternalOnly
    {
        public void Method()
        {
            Console.WriteLine("Доступен только в сборке");
        }
    }

    // Задание 25
    public class PrivateAccessError
    {
        private int privateValue = 10;
        public void ShowValue()
        {
            Console.WriteLine($"Значение: {privateValue}");
        }
    }

    // Задание 31
    public class Base31
    {
        public Base31()
        {
            Console.WriteLine("Базовый конструктор 31");
        }
    }

    public class Derived31 : Base31
    {
        public Derived31() : base()
        {
            Console.WriteLine("Производный конструктор 31");
        }
    }

    // Задание 32
    public class Base32
    {
        public string Value { get; set; }
        public Base32(string value)
        {
            Value = value;
        }
    }

    public class Derived32 : Base32
    {
        public Derived32(string value) : base(value)
        {
            Console.WriteLine($"Получено значение: {value}");
        }
    }

    // Задание 33
    public class Base33
    {
        public int Id { get; set; }
        public Base33(int id)
        {
            Id = id;
        }
    }

    public class Derived33 : Base33
    {
        public string Name { get; set; }
        public Derived33(int id, string name) : base(id)
        {
            Name = name;
        }
    }

    // Задание 34
    public class Base34
    {
        public int Value { get; set; }
        public Base34(int value)
        {
            Value = value;
            Initialize();
        }
        protected virtual void Initialize()
        {
            Console.WriteLine("Инициализация базового класса");
        }
    }

    public class Derived34 : Base34
    {
        public Derived34(int value) : base(value)
        {
            Console.WriteLine($"Значение: {Value}");
        }
    }

    // Задание 35
    public class Base35
    {
        public Base35() { }
        public Base35(string msg)
        {
            Console.WriteLine(msg);
        }
    }

    public class Derived35 : Base35
    {
        public Derived35() : base() { }
        public Derived35(string msg) : base(msg) { }
    }

    // Задание 46
    public class BaseUpcast
    {
        public virtual void Method()
        {
            Console.WriteLine("Базовый метод");
        }
    }

    public class DerivedUpcast : BaseUpcast
    {
        public override void Method()
        {
            Console.WriteLine("Производный метод");
        }
    }

    // Задание 47
    public interface IInterface47
    {
        void InterfaceMethod();
    }

    public class Class47 : IInterface47
    {
        public void InterfaceMethod()
        {
            Console.WriteLine("Реализация интерфейса");
        }
    }

    // Задание 56
    public class BaseDowncast
    {
        public virtual void BaseMethod()
        {
            Console.WriteLine("Базовый метод");
        }
    }

    public class DerivedDowncast : BaseDowncast
    {
        public void DerivedMethod()
        {
            Console.WriteLine("Метод производного класса");
        }
    }

    // Задание 66
    public class PolymorphBase
    {
        public virtual void PolyMethod()
        {
            Console.WriteLine("Базовая полиморфная реализация");
        }
    }

    public class PolymorphDerived : PolymorphBase
    {
        public override void PolyMethod()
        {
            Console.WriteLine("Производная полиморфная реализация");
        }
    }

    // Задание 67
    public abstract class AbstractPolymorph
    {
        public abstract void AbstractPolyMethod();
        public virtual void VirtualPolyMethod()
        {
            Console.WriteLine("Виртуальный метод абстрактного класса");
        }
    }

    public class ConcretePolymorph : AbstractPolymorph
    {
        public override void AbstractPolyMethod()
        {
            Console.WriteLine("Реализация абстрактного метода");
        }
        public override void VirtualPolyMethod()
        {
            Console.WriteLine("Переопределенный виртуальный метод");
        }
    }

    // Задание 68
    public interface IPolymorphic
    {
        void Execute();
    }

    public class Implementation1 : IPolymorphic
    {
        public void Execute()
        {
            Console.WriteLine("Реализация 1");
        }
    }

    public class Implementation2 : IPolymorphic
    {
        public void Execute()
        {
            Console.WriteLine("Реализация 2");
        }
    }

    // Задание 81-90
    public class BaseType
    {
        public virtual void BaseMethod()
        {
            Console.WriteLine("Базовый тип");
        }
    }

    public class DerivedType : BaseType
    {
        public void DerivedMethod()
        {
            Console.WriteLine("Производный тип");
        }
    }

    // Задание 91-100
    public sealed class SealedClass
    {
        public void SealedMethod()
        {
            Console.WriteLine("Метод запечатанного класса");
        }
    }

    public sealed class SealedLogger
    {
        private static SealedLogger instance;
        private SealedLogger() { }
        public static SealedLogger GetInstance()
        {
            if (instance == null)
                instance = new SealedLogger();
            return instance;
        }
        public void Log(string message)
        {
            Console.WriteLine($"[LOG]: {message}");
        }
    }

    public sealed class SealedConfig
    {
        public string ConfigValue { get; private set; }
        public SealedConfig(string value)
        {
            ConfigValue = value;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Выберите номер задания (1-100):");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Animal animal1 = new Animal();
                    animal1.MakeSound();
                    Cat cat = new Cat();
                    cat.MakeSound();
                    break;

                case "2":
                    Vehicle vehicle = new Vehicle();
                    vehicle.Drive();
                    Car car = new Car();
                    car.Drive();
                    Bus bus = new Bus();
                    bus.Drive();
                    break;

                case "3":
                    Circle circle = new Circle { Radius = 5 };
                    Console.WriteLine($"Площадь круга: {circle.GetArea()}");
                    Rectangle rect = new Rectangle { Width = 4, Height = 6 };
                    Console.WriteLine($"Площадь прямоугольника: {rect.GetArea()}");
                    break;

                case "4":
                    BaseClass4 base4 = new BaseClass4();
                    base4.Display();
                    DerivedClass4 derived4 = new DerivedClass4();
                    derived4.Display();
                    break;

                case "5":
                    DerivedClass5 derived5 = new DerivedClass5("Тестовое имя");
                    break;

                case "6":
                    Employee emp = new Employee { Name = "Иван" };
                    emp.Work();
                    Manager mgr = new Manager { Name = "Петр" };
                    mgr.Work();
                    Developer dev = new Developer { Name = "Мария" };
                    dev.Work();
                    break;

                case "7":
                    Student student = new Student { Name = "Алексей", Age = 20, University = "МГУ" };
                    Console.WriteLine($"Студент: {student.Name}, возраст: {student.Age}, университет: {student.University}");
                    break;

                case "8":
                    DerivedClass8 derived8 = new DerivedClass8();
                    derived8.ShowProtected();
                    break;

                case "9":
                    Square square = new Square { Side = 5 };
                    Console.WriteLine($"Площадь квадрата: {square.CalculateArea()}");
                    Console.WriteLine($"Периметр квадрата: {square.CalculatePerimeter()}");
                    break;

                case "10":
                    DerivedClass10 derived10 = new DerivedClass10();
                    derived10.UseCommonMethod();
                    break;

                case "11":
                    ConcreteClass concrete = new ConcreteClass();
                    concrete.AbstractMethod();
                    concrete.VirtualMethod();
                    break;

                case "12":
                    BaseClass12 base12 = new BaseClass12();
                    base12.VirtualMethod();
                    DerivedClass12 derived12 = new DerivedClass12();
                    derived12.VirtualMethod();
                    break;

                case "13":
                    Dog dog = new Dog();
                    dog.MakeSound();
                    Bird bird = new Bird();
                    bird.MakeSound();
                    break;

                case "14":
                    DrawableCircle drawCircle = new DrawableCircle { Radius = 3 };
                    drawCircle.Draw();
                    Console.WriteLine($"Площадь: {drawCircle.GetArea()}");
                    break;

                case "15":
                    Child child = new Child();
                    child.GrandMethod();
                    child.ParentMethod();
                    child.ChildMethod();
                    break;

                case "16":
                    ClassWithProperty obj16 = new ClassWithProperty();
                    obj16.PublicProperty = 50;
                    Console.WriteLine($"Значение через свойство: {obj16.PublicProperty}");
                    break;

                case "17":
                    DerivedProtected derived17 = new DerivedProtected();
                    derived17.ShowData();
                    break;

                case "18":
                    InternalClass internal18 = new InternalClass();
                    internal18.InternalMethod();
                    break;

                case "19":
                    ProtectedInternalClass obj19 = new ProtectedInternalClass();
                    Console.WriteLine($"Protected internal данные: {obj19.data}");
                    break;

                case "20":
                    PublicFieldClass obj20 = new PublicFieldClass();
                    obj20.PublicField = 200;
                    Console.WriteLine($"Public поле: {obj20.PublicField}");
                    break;

                case "21":
                    PrivateProtection obj21 = new PrivateProtection();
                    Console.WriteLine($"Секретное значение: {obj21.GetSecret()}");
                    break;

                case "22":
                    DerivedProtectedMethod obj22 = new DerivedProtectedMethod();
                    obj22.CallProtected();
                    break;

                case "23":
                    DerivedFromProtected obj23 = new DerivedFromProtected();
                    break;

                case "24":
                    InternalOnly obj24 = new InternalOnly();
                    obj24.Method();
                    break;

                case "25":
                    PrivateAccessError obj25 = new PrivateAccessError();
                    obj25.ShowValue();
                    break;

                case "26":
                    Console.WriteLine("Open-класс с public методами демонстрирует открытый доступ");
                    break;

                case "27":
                    Console.WriteLine("Закрытый метод доступен только внутри класса");
                    break;

                case "28":
                    Console.WriteLine("Internal класс доступен в сборке, public - везде");
                    break;

                case "29":
                    Console.WriteLine("Protected internal метод доступен в сборке и наследниках");
                    break;

                case "30":
                    Console.WriteLine("Доступ к приватному свойству через метод класса");
                    break;

                case "31":
                    Derived31 obj31 = new Derived31();
                    break;

                case "32":
                    Derived32 obj32 = new Derived32("Тестовое значение");
                    break;

                case "33":
                    Derived33 obj33 = new Derived33(1, "Объект");
                    Console.WriteLine($"ID: {obj33.Id}, Name: {obj33.Name}");
                    break;

                case "34":
                    Derived34 obj34 = new Derived34(100);
                    break;

                case "35":
                    Derived35 obj35a = new Derived35();
                    Derived35 obj35b = new Derived35("Сообщение из конструктора");
                    break;

                case "36":
                    Console.WriteLine("Передача параметров в базовый конструктор");
                    break;

                case "37":
                    Console.WriteLine("Вызов конструктора для инициализации");
                    break;

                case "38":
                    Console.WriteLine("Инициализация поля базового класса");
                    break;

                case "39":
                    Console.WriteLine("Конструктор с разными типами параметров");
                    break;

                case "40":
                    Console.WriteLine("Конструктор по умолчанию и с параметрами");
                    break;

                case "41":
                    Console.WriteLine("Использование this и base в конструкторах");
                    break;

                case "42":
                    Console.WriteLine("Логика инициализации в базовом конструкторе");
                    break;

                case "43":
                    Console.WriteLine("Конструктор для наследования свойств");
                    break;

                case "44":
                    Console.WriteLine("Поля в базовом конструкторе");
                    break;

                case "45":
                    Console.WriteLine("Цепочка вызова конструкторов");
                    break;

                case "46":
                    DerivedUpcast derivedUp = new DerivedUpcast();
                    BaseUpcast baseUp = derivedUp; 
                    baseUp.Method();
                    break;

                case "47":
                    Class47 obj47 = new Class47();
                    IInterface47 interface47 = obj47;
                    interface47.InterfaceMethod();
                    break;

                case "48":
                    List<BaseUpcast> list48 = new List<BaseUpcast>();
                    list48.Add(new DerivedUpcast());
                    list48.Add(new BaseUpcast());
                    foreach (var item in list48)
                    {
                        item.Method();
                    }
                    break;

                case "49":
                    void AcceptBase(BaseUpcast obj)
                    {
                        obj.Method();
                    }
                    AcceptBase(new DerivedUpcast());
                    break;

                case "50":
                    BaseUpcast[] array50 = new BaseUpcast[] { new DerivedUpcast(), new BaseUpcast() };
                    foreach (var item in array50)
                    {
                        item.Method();
                    }
                    break;

                case "51":
                    Console.WriteLine("Upcast с абстрактным классом");
                    break;

                case "52":
                    Console.WriteLine("Upcast для вызова базовых методов");
                    break;

                case "53":
                    Console.WriteLine("Ссылка на производный как на базовый");
                    break;

                case "54":
                    Console.WriteLine("Преобразование к базовому типу");
                    break;

                case "55":
                    Console.WriteLine("Присваивание производного базовому всегда доступно");
                    break;

                case "56":
                    BaseDowncast baseDown = new DerivedDowncast();
                    DerivedDowncast derivedDown = (DerivedDowncast)baseDown; 
                    derivedDown.DerivedMethod();
                    break;

                case "57":
                    BaseDowncast baseAs = new DerivedDowncast();
                    DerivedDowncast derivedAs = baseAs as DerivedDowncast;
                    if (derivedAs != null)
                    {
                        derivedAs.DerivedMethod();
                    }
                    break;

                case "58":
                    BaseDowncast baseIs = new DerivedDowncast();
                    if (baseIs is DerivedDowncast)
                    {
                        Console.WriteLine("Объект является DerivedDowncast");
                        ((DerivedDowncast)baseIs).DerivedMethod();
                    }
                    break;

                case "59":
                    BaseDowncast baseNull = new BaseDowncast();
                    DerivedDowncast nullCheck = baseNull as DerivedDowncast;
                    if (nullCheck == null)
                    {
                        Console.WriteLine("Приведение вернуло null");
                    }
                    break;

                case "60":
                    try
                    {
                        BaseDowncast baseTry = new BaseDowncast();
                        DerivedDowncast derivedTry = (DerivedDowncast)baseTry;
                    }
                    catch (InvalidCastException ex)
                    {
                        Console.WriteLine($"Ошибка приведения: {ex.Message}");
                    }
                    break;

                case "61":
                    BaseDowncast safeCast = new DerivedDowncast();
                    if (safeCast is DerivedDowncast derived61)
                    {
                        derived61.DerivedMethod();
                    }
                    break;

                case "62":
                    Console.WriteLine("Доступ к методам производного класса после приведения");
                    break;

                case "63":
                    Console.WriteLine("Cast приводит к exception при ошибке");
                    break;

                case "64":
                    Console.WriteLine("Явное приведение для downcast");
                    break;

                case "65":
                    Console.WriteLine("Downcast и вызов специфичных методов");
                    break;

                case "66":
                    PolymorphBase poly66 = new PolymorphDerived();
                    poly66.PolyMethod();
                    break;

                case "67":
                    AbstractPolymorph abs67 = new ConcretePolymorph();
                    abs67.AbstractPolyMethod();
                    abs67.VirtualPolyMethod();
                    break;

                case "68":
                    IPolymorphic[] interfaces = { new Implementation1(), new Implementation2() };
                    foreach (var impl in interfaces)
                    {
                        impl.Execute();
                    }
                    break;

                case "69":
                    PolymorphBase[] polyArray = { new PolymorphBase(), new PolymorphDerived() };
                    foreach (var item in polyArray)
                    {
                        item.PolyMethod();
                    }
                    break;

                case "70":
                    Console.WriteLine("Несколько производных от одного базового");
                    break;

                case "71":
                    Console.WriteLine("Интерфейсный полиморфизм с as");
                    break;

                case "72":
                    Console.WriteLine("Динамический dispatch");
                    break;

                case "73":
                    Console.WriteLine("Перегрузка методов в производном");
                    break;

                case "74":
                    Console.WriteLine("Полиморфизм при передаче в методы");
                    break;

                case "75":
                    Console.WriteLine("Виртуальные и абстрактные методы");
                    break;

                case "76":
                    Console.WriteLine("Интерфейсные методы с реализациями");
                    break;

                case "77":
                    Console.WriteLine("Runtime полиморфизм");
                    break;

                case "78":
                    Console.WriteLine("Базовый тип для производных объектов");
                    break;

                case "79":
                    Console.WriteLine("Полиморфная обработка коллекций");
                    break;

                case "80":
                    Console.WriteLine("Override для динамического изменения");
                    break;

                case "81":
                    BaseType base81 = new DerivedType();
                    if (base81 is DerivedType)
                    {
                        Console.WriteLine("Объект является DerivedType");
                    }
                    break;

                case "82":
                    BaseType base82 = new DerivedType();
                    DerivedType derived82 = base82 as DerivedType;
                    if (derived82 != null)
                    {
                        derived82.DerivedMethod();
                    }
                    break;

                case "83":
                    object obj83 = "Строка";
                    if (obj83 is string)
                    {
                        Console.WriteLine("Объект - строка");
                    }
                    break;

                case "84":
                    BaseType base84 = new DerivedType();
                    DerivedType safe84 = base84 as DerivedType;
                    safe84?.DerivedMethod();
                    break;

                case "85":
                    BaseType base85 = new BaseType();
                    DerivedType null85 = base85 as DerivedType;
                    Console.WriteLine($"Результат as: {(null85 == null ? "null" : "не null")}");
                    break;

                case "86":
                    BaseType base86 = new DerivedType();
                    var result86 = base86 as DerivedType;
                    if (result86 != null)
                    {
                        Console.WriteLine("Успешное приведение");
                    }
                    break;

                case "87":
                    Console.WriteLine("Cast с обработкой исключений");
                    break;

                case "88":
                    Console.WriteLine("Методы интерфейса после as");
                    break;

                case "89":
                    Console.WriteLine("Проверка типа и вызов метода");
                    break;

                case "90":
                    Console.WriteLine("Сравнение is и as");
                    break;

                case "91":
                    SealedClass sealed91 = new SealedClass();
                    sealed91.SealedMethod();
                    Console.WriteLine("Нельзя унаследоваться от sealed класса");
                    break;

                case "92":
                    Console.WriteLine("Sealed класс с закрытым методом");
                    break;

                case "93":
                    Console.WriteLine("Sealed предотвращает наследование");
                    break;

                case "94":
                    Console.WriteLine("Нельзя переопределить sealed метод");
                    break;

                case "95":
                    SealedClass sealed95 = new SealedClass();
                    sealed95.SealedMethod();
                    break;

                case "96":
                    Console.WriteLine("Sealed класс с ограничением на конструктор");
                    break;

                case "97":
                    SealedLogger logger = SealedLogger.GetInstance();
                    logger.Log("Тестовое сообщение");
                    break;

                case "98":
                    SealedConfig config = new SealedConfig("Конфиденциальные данные");
                    Console.WriteLine($"Config: {config.ConfigValue}");
                    break;

                case "99":
                    Console.WriteLine("Sealed класс с защищенными свойствами");
                    break;

                case "100":
                    Console.WriteLine("Sealed класс для контрольных объектов");
                    break;

                default:
                    Console.WriteLine("Неверный выбор. Введите число от 1 до 100.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}