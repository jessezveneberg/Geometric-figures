using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp16
{
    // Абстрактний клас для геометричних фігур
    [Serializable]
    public abstract class Shape
    {
        public abstract double CalculateVolume();
        public abstract string GetDescription();
    }
}
