using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika16
{
    internal class Vector
    {
        private double[] components;

        public Vector(params double[] _components)
        {
            components = _components;
        }

        public double this[int index]
        {
            get
            {
                if (index >= 0 && index < components.Length)
                    return components[index];
                return 0;
            }
            set
            {
                if (index >= 0 && index < components.Length)
                    components[index] = value;
            }
        }
        public static double operator *(Vector a, Vector b)
        {
            if (a.components.Length != b.components.Length)
            {
                Console.WriteLine("Векторы должны быть одинаковой длины");
            }

            double result = 0;
            for (int i = 0; i < a.components.Length; i++)
            {
                result += a[i] * b[i];
            }
            return result;
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", components) + "]";
        }
    }
}
