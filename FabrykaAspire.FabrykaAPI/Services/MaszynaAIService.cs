using FabrykaAPI.Models;
using FabrykaModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using System.Text;

namespace FabrykaAPI.Services;

public class MaszynaAIService(
//    IChatClient chatClient,
    FabrykaDbContext dbContext,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
{
    
    VectorStoreCollection<int, MaszynaVector>? maszynaVectorCollection;
    //FabrykaDbContext? dbContext;

    public async Task<IEnumerable<Maszyna>> SearchMachinesAsync(string query)
    {  

        if (maszynaVectorCollection == null || !await maszynaVectorCollection.CollectionExistsAsync())
        {
            await InitEmbeddingsAsync();
        }

        try
        {
            var result = await embeddingGenerator.GenerateVectorAsync(query);
            var vectorSearchQuery = result.ToArray();

            var results = maszynaVectorCollection.SearchAsync(vectorSearchQuery, top: 3);

            List<Maszyna> maszyny = [];

            var ids = await results.Select(r => r.Record.Id).ToListAsync();

            maszyny = dbContext.Maszyny.Include(m => m.Hala).Where(m => ids.Any(i => i == m.Id)).ToList();


            return maszyny;
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task InitEmbeddingsAsync()
    {

        var vectorProductStore = new InMemoryVectorStore();
        maszynaVectorCollection = vectorProductStore.GetCollection<int, MaszynaVector>("products");

        await maszynaVectorCollection.EnsureCollectionExistsAsync();

        var maszyny = await dbContext.Maszyny.Include(m => m.Hala).ToListAsync();
        foreach (var maszyna in maszyny)
        {
            var maszynaInfo = $"[Maszyna: {maszyna.Nazwa}], uruchomiona: [{maszyna.DataUruchomienia}], hala: [{maszyna.Hala.Nazwa}, funkcja: [{maszyna.Opis}]";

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
    }
}
