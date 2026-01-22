namespace FitnesProject.Models
{
    public class Trainer : BaseEntity
    {
        public string Name { get; set; }
        public string Desctipton { get; set; }
        public string Image { get; set; }

        public int RoleId { get; set; }

        public Role Role { get; set; }
    }
}
