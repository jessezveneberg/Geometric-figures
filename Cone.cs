using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp16
{
    // Клас для конуса
    [Serializable]
    public class Cone : Shape
    {
        private double radius;
        private double height;

        public Cone(double radius, double height)
        {
            this.radius = radius;
            this.height = height;
        }

        public override double CalculateVolume()
        {
            return (1.0 / 3.0) * Math.PI * Math.Pow(radius, 2) * height;
        }

        public override string GetDescription()
        {
            return $"Конус (радіус: {radius}, висота: {height})";
        }
    }
}
