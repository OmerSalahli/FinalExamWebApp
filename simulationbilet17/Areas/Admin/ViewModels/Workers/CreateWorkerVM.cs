using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using simulationbilet17.Models;

namespace simulationbilet17.Areas.Admin.ViewModels.Workers
{
    public class CreateWorkerVM
    {
        public string Name { get; set; }

        public string Description { get; set; }

        //public string Image { get; set; }

        public int DesignationId { get; set; }

        //public Designation Designation { get; set; }
        public List<Designation>? Designations { get; set; }


        public IFormFile ImageFile { get; set; }
    }
}
