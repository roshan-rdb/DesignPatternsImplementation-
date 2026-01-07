using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern
{
    public interface IFlyBehavior
    {
        void Fly();
    }

    public class FlyWithWing : IFlyBehavior
    {
        public void Fly()
        {
            Console.WriteLine("I am flying.");
        }
    }

    public class FlyNoWay : IFlyBehavior
    {
        public void Fly()
        {
            Console.WriteLine("I can not fly.");
        }
    }

    public interface IQuackBehavior 
    {
        void Quack();
    }

    public class Quack : IQuackBehavior
    {
        void IQuackBehavior.Quack() 
        {
            Console.WriteLine("Quack");
        }
    }

    public class MuteQuack : IQuackBehavior
    {
        public void Quack()
        {
            Console.WriteLine("Silence");
        }
    }

    public class Squeak : IQuackBehavior
    {
        public void Quack()
        {
            Console.WriteLine("Squeak");
        }
    }

    public abstract class Duck
    {
        private IFlyBehavior _flyBehavior;
        private IQuackBehavior _quackBehavior;

        protected Duck(IFlyBehavior flyBehavior, IQuackBehavior quackBehavior)
        {
            this._flyBehavior = flyBehavior;
            this._quackBehavior = quackBehavior;
        }

        public abstract void Display();

        public void Swim()
        {
            Console.WriteLine("All the Duck can Swim");
        }
        public void PerformFly()
        {
            _flyBehavior.Fly();
        }
        public void PerformQuack()
        {
            _quackBehavior.Quack();
        }

        public void SetFlyBehavior(IFlyBehavior flyBehavior)
        {
            this._flyBehavior = flyBehavior;
        }

        public void SetQuackBehavior(IQuackBehavior quackBehavior)
        {
            this._quackBehavior = quackBehavior;
        }
    }

    public class MallardDuck : Duck
    {
        public MallardDuck() : base(new FlyWithWing(), new Quack())
        {
        }

        public override void Display()
        {
            Console.WriteLine("I am real mallard Duck");
        }
    }
}
