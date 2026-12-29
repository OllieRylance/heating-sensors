namespace ProtoTeam.Core.Models
{
    public class Room
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<Component> Components { get; set; }
    }
}
