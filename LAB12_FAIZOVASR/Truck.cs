using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB12_FAIZOVASR
{
    public class Truck : Vehicle
    {
        private double fuelConsumption;
        private double cargoWeight;      
        private bool hasTrailer;        

        public double FuelConsumption { get; set; }  
        public double CargoWeight { get; set; }      
        public bool HasTrailer { get; set; }         

        

        public Truck(string modelName, double averageSpeed, int passengerCount, double fuelConsumption, double cargoWeight)
            : base(modelName, averageSpeed, passengerCount, fuelConsumption)  
        {
            FuelConsumption = fuelConsumption;
            CargoWeight = cargoWeight;
            HasTrailer = cargoWeight > 1000;
        }

       
        public override double CalculateFuel(double distance)
        {
            double extraFuel = CargoWeight / 1000 * 0.5;
            double totalConsumption = FuelConsumption + extraFuel;
            return (totalConsumption * distance) / 100;
        }

       
        public override string GetInfo()
        {
            string trailerInfo = HasTrailer ? "с прицепом" : "без прицепа";
            return $"Грузовик - {base.GetInfo()},  Груз: {CargoWeight} кг, {trailerInfo}";
        }
    }
}
