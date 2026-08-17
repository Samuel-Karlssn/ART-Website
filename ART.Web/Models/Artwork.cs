using System;

namespace ART.Web.Models
{

    public class Artwork
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public ArtworkStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
