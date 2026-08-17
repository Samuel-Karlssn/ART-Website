using System;

namespace ART.Web.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int ArtworkId { get; set; }

        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;

        public Artwork? Artwork { get; set; }
    }
}

