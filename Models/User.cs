namespace TeamPanelCRM.Models
{
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsRemoved { get; set; }
        public bool IsAdded { get; set; }
    }
}
