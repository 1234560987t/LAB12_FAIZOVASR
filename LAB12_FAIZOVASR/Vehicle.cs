using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB12_FAIZOVASR
{
    public class Vehicle
    {
        
        private string modelName;       
        private double averageSpeed;     
        private int passengerCount;     

       
        public string ModelName { get; set; }       
        public double AverageSpeed { get; set; }    
        public int PassengerCount { get; set; }
        public double FuelConsumption { get; set; }



        public Vehicle(string modelName, double averageSpeed, int passengerCount, double fuelConsumption)
        {
            ModelName = modelName;
            AverageSpeed = averageSpeed;
            PassengerCount = passengerCount;
            FuelConsumption = fuelConsumption;
        }

       
        
        public virtual double CalculateFuel(double distance)
        {
            return (FuelConsumption * distance) / 100; ;
        }

       
       
        
        public double CalculateTime(double distance)
        {
            if (distance <= 0)
                return 0;
            return distance / AverageSpeed;
        }

        
        public virtual string GetInfo()
        {
            return $"{ModelName}, Скорость: {AverageSpeed} км/ч, Пассажиры: {PassengerCount}";
        }
    }
}
