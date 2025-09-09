using MongoDB.Driver;

namespace ProjetoMongoDb.Models
{
    public class ContextMongodb
    {
        public static string ConnectionString { get; set; }
        public static string DatabaseName { get; set; }
        public static bool Isssl { get; set; }
        public IMongoDatabase _database { get; }
        public ContextMongodb()
        {
            try
            {
                MongoClientSettings settings = MongoClientSettings.FromUrl(new MongoUrl(ConnectionString));
                if (Isssl)
                {
                    settings.SslSettings = new SslSettings
                    {
                        EnabledSslProtocols = System.Security.Authentication.SslProtocols.Tls12
                    }
                }
                var mongoclient = MongoClient(settings);
                _database = mongoclient.GetDatabase(DatabaseName);
            }
            catch (Exception) 
            {
                throw new Exception("nao foi possivel conectar no mongodb");
            }
        }//fim do construtor
        


    }//fim da classe
}
