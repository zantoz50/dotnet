using System.Text.Json.Serialization;

namespace LearnDotNet.Application.Models.Author
{
    public class AuthorsModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string DOB { get; set; }
        public bool IsActive { get; set; }
        [JsonIgnore]
        public string CreatedBy { get; set; }
    }
}
