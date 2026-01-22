using System.ComponentModel.DataAnnotations.Schema;
using simulationbilet17.Models;

namespace simulationbilet17.Areas.Admin.ViewModels.Workers
{
    public class UpdateWorkerVM
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string Image { get; set; }

        public int DesignationId { get; set; }

        public Designation Designation { get; set; }
        public List<Designation> Designations { get; set; } = new();

        [NotMapped]

        public IFormFile? ImageFile { get; set; }
    }
}
