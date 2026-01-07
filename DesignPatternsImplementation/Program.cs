using DesignPattern;

//Design Pattern 1 : Strategy Design pattern

var mallardDuck = new MallardDuck();
mallardDuck.PerformFly();
mallardDuck.PerformQuack();

// Runtime change the behavior

mallardDuck.SetFlyBehavior(new FlyNoWay());
mallardDuck.SetQuackBehavior(new MuteQuack());

mallardDuck.PerformFly();
mallardDuck.PerformQuack();