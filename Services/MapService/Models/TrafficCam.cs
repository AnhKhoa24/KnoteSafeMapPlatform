using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MapService.Models
{
   public class TrafficCam
   {
      [BsonId]
      [BsonRepresentation(BsonType.ObjectId)]
      public string? Id { get; set; }

      [BsonElement("desc")]
      public string? Description { get; set; }

      [BsonElement("lat")]
      public double Latitude { get; set; }

      [BsonElement("lon")]
      public double Longitude { get; set; }

      [BsonElement("url")]
      public object? Url { get; set; }

      [BsonElement("camId")]
      public string? camId { get; set; }

      [BsonElement("maquan")]
      public string? maquan { get; set; }


      [BsonElement("tenquan")]
      public string? tenquan { get; set; }
   }
}
