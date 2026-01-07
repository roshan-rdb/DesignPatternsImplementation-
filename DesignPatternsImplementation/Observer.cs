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
        public void RegisterObserver(IObserver observer)
        {
            throw new NotImplementedException();
        }

        public void RemoveObserver(IObserver observer)
        {
            throw new NotImplementedException();
        }
        public void NotifyObservers()
        {
            throw new NotImplementedException();
        }

    }
}
