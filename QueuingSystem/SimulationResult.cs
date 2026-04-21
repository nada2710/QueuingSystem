using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueuingSystem
{
    public class SimulationResult
    {
        public int TotalCustomers { get; set; }
        public double AvgDelay { get; set; }
        public double AvgQueue { get; set; }
        public double Utilization { get; set; }
    }
}
