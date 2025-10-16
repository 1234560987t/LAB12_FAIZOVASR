using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB12_FAIZOVASR
{
    public class Car : Vehicle
    {
        private double fuelConsumption;  
        private string color;           

        public double FuelConsumption { get; set; }  
        public string Color { get; set; }           

       
        public Car(string modelName, double averageSpeed, int passengerCount, double fuelConsumption)
            : base(modelName, averageSpeed, passengerCount, fuelConsumption) 
        {
           
            Color = "Серебристая";
        }

       
       

       
        public override string GetInfo()
        {
            return $"Автомобиль - {base.GetInfo()},  Цвет: {Color}";
        }
    }
}
