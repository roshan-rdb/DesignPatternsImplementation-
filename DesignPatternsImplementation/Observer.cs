using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatternsImplementation
{
    public interface ISubject
    {
        public void RegisterObserver(IObserver observer);
        public void RemoveObserver(IObserver observer);
        public void NotifyObservers();
    }

    public interface IObserver
    {
        public void Update(double temp, double humidity, double pressure);
    }

    public interface IDisplayElement
    {
        public void Display();
    }

    public class WeatherData : ISubject
    {
        private List<IObserver> observers;
        private double temperature;
        private double humidity;
        private double pressure;
        public WeatherData()
        {
            observers = new List<IObserver>();
        }
        public void RegisterObserver(IObserver observer)
        {
            observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            observers.Remove(observer);
        }
        public void NotifyObservers()
        {
            foreach(IObserver observer in observers)
            {
                observer.Update(temperature, humidity, pressure);
            }
        }

        public void SetMesurements(double temperature, double humidity, double pressure)
        {
            this.temperature = temperature;
            this.pressure = pressure;
            this.humidity = humidity;
            NotifyObservers();
        }
    }

    public class CurrentConditionDisplay : IObserver, IDisplayElement
    {
        private double temperature;
        private double humidity;
        private double pressure;
        private ISubject weatherData;

        public CurrentConditionDisplay(ISubject weatherData)
        {
            this.weatherData = weatherData;
            weatherData.RegisterObserver(this);
        }
        public void Display()
        {
           Console.WriteLine($"Current Conditions: Temperature : {temperature}, Humidity : {humidity}, Pressure : {pressure}");
        }

        public void Update(double temp, double humidity, double pressure)
        {
            this.pressure = pressure;
            this.temperature = temp;
            this.humidity = humidity;
            Display();
        }
    }
}
