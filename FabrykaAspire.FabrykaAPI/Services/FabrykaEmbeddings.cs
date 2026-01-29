using FabrykaAPI.Models;
using FabrykaModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace FabrykaAPI.Services
{
    public class FabrykaEmbeddings
    {
        VectorStoreCollection<int, MaszynaVector>? maszynaVectorCollection;


        public async Task<VectorStoreCollection<int, MaszynaVector>?> InitEmbeddingsAsync(
            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
            FabrykaDbContext dbContext)
        {
            try
            {
                var vectorProductStore = new InMemoryVectorStore();
                maszynaVectorCollection = vectorProductStore.GetCollection<int, MaszynaVector>("products");

                await maszynaVectorCollection.EnsureCollectionExistsAsync();

                var maszyny = await dbContext.Maszyny.Include(m => m.Hala).ToListAsync();
                foreach (var maszyna in maszyny)
                {
                    var maszynaInfo = $"Maszyna: {maszyna.Nazwa}, uruchomiona: {maszyna.DataUruchomienia}, hala: {maszyna.Hala.Nazwa}, funkcja: {maszyna.Opis}";

                    try
                    {
                        var productVector = new MaszynaVector
                        {
                            Id = maszyna.Id,
                            Nazwa = maszyna.Nazwa,
                            DataUruchomienia = maszyna.DataUruchomienia,
                            Opis = maszyna.Opis,
                            Hala = maszyna.Hala.Nazwa,
                            DescriptionEmbedding = await embeddingGenerator.GenerateVectorAsync(maszynaInfo)
                        };

                        await maszynaVectorCollection.UpsertAsync(productVector);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error generating embedding for machine {maszyna.Nazwa}: {ex.Message}");
                    }
                }

                return maszynaVectorCollection;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing embeddings: {ex.Message}");
                return null;
            }
        }

        internal async Task<IEnumerable<int>> SearchAsync(IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, string query, int top)
        {
            var result = await embeddingGenerator.GenerateVectorAsync(query);
            var vectorSearchQuery = result.ToArray();

            var results = maszynaVectorCollection?.SearchAsync(vectorSearchQuery, top);

            if (results == null)
            {
                return Enumerable.Empty<int>();
            }

            List<Maszyna> maszyny = [];

            return await results.Select(r => r.Record.Id).ToListAsync();

        }
    }
}
