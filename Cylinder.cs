using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp16
{
    // Клас для циліндра
    [Serializable]
    public class Cylinder : Shape
    {
        private double radius;
        private double height;

        public Cylinder(double radius, double height)
        {
            this.radius = radius;
            this.height = height;
        }

        public override double CalculateVolume()
        {
            return Math.PI * Math.Pow(radius, 2) * height;
        }

        public override string GetDescription()
        {
            return $"Циліндр (радіус: {radius}, висота: {height})";
        }
    }
}
