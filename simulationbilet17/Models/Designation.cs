using simulationbilet17.Models.Base;

namespace simulationbilet17.Models
{
    public class Designation : BaseEntity
    {
        public string Name { get; set; }

        public List<Worker> Worker { get; set; }=new List<Worker>();
    }
}
