using System;
using System.Collections.Generic;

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

        public List<ArtworkImage> Images { get; set; } = new();

        public ArtworkStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
