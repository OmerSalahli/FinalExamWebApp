using simulationbilet17.Models.Base;

namespace simulationbilet17.Models
{
    public class Worker : BaseEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Image { get; set; }

        public int DesignationId { get; set; }

        public Designation Designation { get; set; }
    }
}
