using FitnesProject.Models;

namespace FitnesProject.Areas.AdminPanel.ViewModels
{
    public class CreateTrainerVM
    {

        public IFormFile Photo{ get; set; }
      
        public string Name { get; set; }

        public string Description { get; set; }

        public int? RoleId { get; set; }

        public List<Role>? Roles { get; set; }
    }
}
