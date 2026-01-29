using FabrykaAPI.Models;
using FabrykaModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Connectors.InMemory;
using System.Text;

namespace FabrykaAPI.Services;

public class MaszynaAIService(
    FabrykaDbContext dbContext,
    FabrykaEmbeddings fabrykaEmbeddings,
    [FromKeyedServices(ServiceKeys.Embedding)] IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator)
{
    
   

    public async Task<IEnumerable<Maszyna>> SearchMachinesAsync(string query)
    {  
        try
        {        
            var results = await fabrykaEmbeddings?.SearchAsync(embeddingGenerator, query, top: 3);

            return dbContext.Maszyny.Where(m => results.Any(i => i == m.Id)).ToList();
        }
        catch
        {
            return Enumerable.Empty<Maszyna>();
        }
    }

 }
