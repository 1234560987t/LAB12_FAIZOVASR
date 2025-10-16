using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB12_FAIZOVASR
{
    public class Bicycle : Vehicle
    {
        
        private string type;

        public string Type { get; set; }

       
        public Bicycle(string modelName, double averageSpeed, int passengerCount)
            : base(modelName, averageSpeed, passengerCount,0)  
        {
            Type = "Горный";
        }

       
        public override double CalculateFuel(double distance)
        {
            return 0;
        }

       
        public override string GetInfo()
        {
            return $"Велосипед ({Type}) - {base.GetInfo()}";
        }
    }
}
