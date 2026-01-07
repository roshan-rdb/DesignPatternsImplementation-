using DesignPattern;
using DesignPatternsImplementation;

//Design Pattern 1 : Strategy Design pattern

var mallardDuck = new MallardDuck();
mallardDuck.PerformFly();
mallardDuck.PerformQuack();

// Runtime change the behavior

mallardDuck.SetFlyBehavior(new FlyNoWay());
mallardDuck.SetQuackBehavior(new MuteQuack());

mallardDuck.PerformFly();
mallardDuck.PerformQuack();

// Design Pattern 2 : Observer Design Pattern

var weatherData = new WeatherData();

var currentConditionDisplay = new CurrentConditionDisplay(weatherData);
weatherData.SetMesurements(80, 65, 30);