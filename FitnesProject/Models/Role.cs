namespace FitnesProject.Models
{
    public class Role : BaseEntity
    {
        public string Name { get; set; }

        public List<Trainer> Trainers { get; set; }

    }
}
