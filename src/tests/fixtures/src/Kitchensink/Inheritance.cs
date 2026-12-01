using System;
using System.Collections;
using System.Collections.Generic;
using ExternalLib;

namespace Kitchensink.Inheritance
{
    // ---- Hiérarchie : abstract / virtual / override / sealed override / new ----
    public abstract class Shape
    {
        protected Shape(string name) { Name = name; }
        public string Name { get; }
        public abstract double Area { get; }                 // propriété abstraite
        public abstract double Perimeter();                  // méthode abstraite
        public virtual string Describe() => $"{Name}: area={Area:F2}";
        public void NonVirtual() { }
        public virtual void WillBeHidden() { }
    }

    public class Circle : Shape
    {
        public double Radius { get; }
        public Circle(double r) : base("circle") { Radius = r; }
        public override double Area => Math.PI * Radius * Radius;
        public override double Perimeter() => 2 * Math.PI * Radius;
        public sealed override string Describe() => "round " + base.Describe(); // call (non virtuel) vers base
        public new void WillBeHidden() { }                   // newslot hide-by-sig
    }

    public class Rectangle : Shape
    {
        public double W { get; }
        public double H { get; }
        public Rectangle(double w, double h) : base("rect") { W = w; H = h; }
        public override double Area => W * H;
        public override double Perimeter() => 2 * (W + H);
        public new virtual void WillBeHidden() { }           // newslot virtual
    }

    public class Square : Rectangle
    {
        public Square(double s) : base(s, s) { }
        public override void WillBeHidden() { }
    }

    // Héritage depuis un type d'une autre assembly (TypeRef -> AssemblyRef)
    public class LocalFromExternal : ExternalBase, IExternalService
    {
        public override int Compute(int x) => x * _baseValue;
        public override string Describe() => "local:" + base.Describe();
        public void Execute() { }
        public int Priority => 7;
    }

    // Héritage d'un générique externe instancié (TypeSpec)
    public class StringHolder : ExternalGeneric<string> { }

    // ---- Interfaces ----
    public interface IAnimal
    {
        string Sound { get; }
        void Speak();
        string Kind => "animal";                            // default interface property
        void Sleep() => Console.WriteLine("zzz");            // default interface method
        static int Count;                                   // static field dans interface
        static virtual string Category => "living";         // static virtual
        static abstract IAnimal Create();                   // static abstract (C# 11)
        event EventHandler? Noise;                          // event dans interface
    }

    public interface IPet : IAnimal                         // héritage d'interface
    {
        string Owner { get; set; }
        void IAnimal.Sleep() => Console.WriteLine("pet zzz"); // override explicite d'une default method
    }

    public interface IWalker { void Move(); }
    public interface ISwimmer { void Move(); }

    public class Dog : IPet, IWalker, ISwimmer, IEnumerable<string>
    {
        public string Sound => "woof";
        public string Owner { get; set; } = "";
        public void Speak() => Console.WriteLine(Sound);
        public static IAnimal Create() => new Dog();
        public event EventHandler? Noise;

        // Implémentations explicites -> table MethodImpl
        void IWalker.Move() => Console.WriteLine("walk");
        void ISwimmer.Move() => Console.WriteLine("swim");
        public IEnumerator<string> GetEnumerator() { yield return Sound; }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        static string IAnimal.Category => "canine";          // impl explicite d'un static virtual
    }

    // Interface générique covariante / contravariante
    public interface IProducer<out T> { T Produce(); }
    public interface IConsumer<in T> { void Consume(T item); }
    public class Factory : IProducer<Dog>, IConsumer<object>
    {
        public Dog Produce() => new Dog();
        public void Consume(object item) { }
    }
}
