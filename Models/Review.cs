using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CinemaMvc.Models;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int MovieId { get; set; }

    [Required(ErrorMessage = "Le nom du client est obligatoire.")]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Le commentaire est obligatoire.")]
    [StringLength(2000)]
    public string Comment { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new();
    public BsonDocument? ExtraData { get; set; }
}
