using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp16
{
    // Клас для складеної фігури
    [Serializable]
    public class CompositeShape : Shape
    {
        private List<Shape> shapes;

        public CompositeShape()
        {
            shapes = new List<Shape>();
        }

        public void AddShape(Shape shape)
        {
            shapes.Add(shape);
        }

        public override double CalculateVolume()
        {
            double totalVolume = 0;
            foreach (var shape in shapes)
            {
                totalVolume += shape.CalculateVolume();
            }
            return totalVolume;
        }

        public override string GetDescription()
        {
            return "Складена фігура";
        }
    }
}
