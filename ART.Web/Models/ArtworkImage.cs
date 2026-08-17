using System;

namespace ART.Web.Models
{
    public class ArtworkImage
    {
        public int Id { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public int SortOrder { get; set; }

        public int ArtworkId { get; set; }

        public Artwork? Artwork { get; set; }
    }
}