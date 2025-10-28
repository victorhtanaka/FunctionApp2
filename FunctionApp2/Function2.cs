using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson; // Add MongoDB driver

namespace FunctionApp2
{
    public class Function2
    {
        private readonly ILogger _logger;
        private readonly IMongoDatabase _database;

        public Function2(ILoggerFactory loggerFactory, IConfiguration configuration)
        {
            _logger = loggerFactory.CreateLogger<Function2>();
            // Use MongoDB connection string from configuration
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var mongoConnectionString = configuration["MongoConnectionString"];
            var mongoDatabaseName = configuration["MongoDatabaseName"] ?? "SampleDb";
            var client = new MongoClient(mongoConnectionString);
            _database = client.GetDatabase(mongoDatabaseName);
        }

        [Function("Function2")]
        public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "text/plain; charset=utf-8");

            response.WriteString("Welcome to Azure Functions!");

            return response;
        }

        [Function("CreateTable")]
        public async Task<HttpResponseData> CreateTable(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "createtable")] HttpRequestData req)
        {
            _logger.LogInformation("CreateTable endpoint called.");

            var response = req.CreateResponse();

            // In MongoDB, collections are created automatically when you insert the first document.
            // To mimic "table creation", we can create a collection if it doesn't exist.
            var collectionName = "SampleTable";
            try
            {
                var filter = new BsonDocument("name", collectionName);
                var collections = await _database.ListCollectionsAsync(new ListCollectionsOptions { Filter = filter });
                if (!await collections.AnyAsync())
                {
                    await _database.CreateCollectionAsync(collectionName);
                }
                response.StatusCode = HttpStatusCode.OK;
                await response.WriteStringAsync("Coleção 'SampleTable' criada com sucesso (ou já existe).");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar a coleção.");
                response.StatusCode = HttpStatusCode.InternalServerError;
                await response.WriteStringAsync($"Erro ao criar a coleção: {ex.Message}");
            }

            return response;
        }
    }
}
