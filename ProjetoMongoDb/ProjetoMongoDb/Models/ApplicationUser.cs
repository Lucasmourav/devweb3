using MongoDbGenericRepository.Attributes;
using AspNetCore.Identity.MongoDbCore.Models;
namespace ProjetoMongoDb.Models
{
    [CollectionName("Users")]
    public class ApplicationUser : MongoIdentityUser
    {
        public string NomeCompleto { get; set; }
    }
}
