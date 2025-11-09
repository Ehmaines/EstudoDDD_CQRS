using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.Infrastructure.Persistence.Mongo
{
    public class TarefaReadModelRepository : ITarefaReadModelRepository
    {
        private readonly IMongoCollection<TarefaDto> _tarefasCollection;
        public TarefaReadModelRepository(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoConnection");
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("A string de conexão 'MongoConnection' não foi encontrada.");
            }

            var mongoUrl = new MongoUrl(connectionString);
            var mongoClient = new MongoClient(mongoUrl);

            var database = mongoClient.GetDatabase("TaskManagerReadDb");

            _tarefasCollection = database.GetCollection<TarefaDto>("Tarefas");
        }

        public async Task<IEnumerable<TarefaDto>> GetAllAsync()
        {
            return await _tarefasCollection.Find(_ => true).ToListAsync();
        }

        public async Task SaveAsync(TarefaDto tarefa)
        {
            var filter = Builders<TarefaDto>.Filter.Eq(t => t.Id, tarefa.Id);
            var options = new ReplaceOptions { IsUpsert = true };

            await _tarefasCollection.ReplaceOneAsync(filter, tarefa, options);
        }
    }
}
