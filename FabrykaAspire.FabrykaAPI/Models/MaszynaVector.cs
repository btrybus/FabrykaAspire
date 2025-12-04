using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.VectorData;

namespace FabrykaAPI.Models
{
    public class MaszynaVector
    {
        [VectorStoreKey]
        public int Id { get; set; }
        [VectorStoreData]
        public string Nazwa { get; set; } = default!;

        [VectorStoreData]
        public string? Opis { get; set; } = default!;

        [VectorStoreData]
        public DateTime? DataUruchomienia { get; set; } = default!;
        [VectorStoreData]
        public string? Hala { get; set; }
 
        [NotMapped]
        [VectorStoreVector(384)]
        public ReadOnlyMemory<float>? DescriptionEmbedding { get; set; }
    }
}
