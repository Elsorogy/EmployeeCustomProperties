namespace Pioneers.ViewModels
{
    public class DisplayEmployeeViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public Dictionary<string, string?> Properties { get; set; } = new();
    }
}
