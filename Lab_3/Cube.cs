using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Cube
    {
        public double length;
        public double volume;

        public Cube (int length)
        {
            this.length = length;
            this.volume = length * length * length;
        }
    }
}
