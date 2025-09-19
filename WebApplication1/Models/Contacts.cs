namespace ContactsApi.Models
{
    public class Contacts
    {
        public int id { get; set; }
        public string name { get; set; } = ""; // why do this ? ""
        public string email { get; set; } = "";
        public string? phone { get; set; }
        public int? age { get; set; }
    }
}
