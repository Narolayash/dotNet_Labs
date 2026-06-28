using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    public class SpeedLimitExceeded : Exception
    {
        public SpeedLimitExceeded(string message) : base(message) { }
    }


    internal class Car : Vehicle 
    {
        public double permittedLimit;
        double currectSpeed;

        public Car(string type, double permittedLimit) : base(type)
        {
            this.permittedLimit = permittedLimit;
        }

        public void increaseSpeed ()
        {
            if (currectSpeed + 100 > permittedLimit)
            {
                throw new SpeedLimitExceeded("Marvi chhe k shu??");
            }
            currectSpeed += 100;
        }

        public double getSpeed() { return currectSpeed; }
    }
}
