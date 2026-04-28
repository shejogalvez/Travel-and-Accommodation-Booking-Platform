using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Utils
{
    public interface IRandomGenerator
    {
        int NextInt(int minValue = 0, int maxValue = int.MaxValue);
        int NextInt(int maxValue);
    }

    public class RandomGenerator : IRandomGenerator
    {
        private Random Instance { get; set; } = new();

        public int NextInt(int minValue = 0, int maxValue = int.MaxValue)
        {
            return Instance.Next(minValue, maxValue);
        }
        public int NextInt(int maxValue) => Instance.Next(maxValue);
    }
}