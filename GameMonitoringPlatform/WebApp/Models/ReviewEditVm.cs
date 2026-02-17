namespace WebApp.Models
{
    public class ReviewEditVm
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public int Rating { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
    }
}
