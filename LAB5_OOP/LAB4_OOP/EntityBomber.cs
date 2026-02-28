using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB4_OOP
{
    
    public enum EngineCount
    {
        Two = 2,
        Four = 4,
        Six = 6
    }
    public class EntityBomber
    {
        public int Speed { get; private set; }
        public double Weight { get; private set; }
        public Color BodyColor { get; private set; }
        public EngineCount Engines { get; private set; } // усложнение

        public double Step => Speed * 100 / Weight;

        public void Init(int speed, double weight, Color bodyColor, EngineCount engines)
        {
            Speed = speed;
            Weight = weight;
            BodyColor = bodyColor;
            Engines = engines;
        }
    }
}
