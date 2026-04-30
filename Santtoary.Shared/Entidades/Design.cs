namespace Santtooary.Shared.Entidades
{
    public class Design
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string ImageUrl { get; set; }

        public decimal Price { get; set; }

        public int ArtistId { get; set; }
        public Artist Artist { get; set; }
    }
}
