using AspNetCore.Identity.MongoDbCore.Models;
using MongoDbGenericRepository.Attributes;
namespace ProjetoMongoDb.Models
{
    [CollectionName("Roles")]
    public class ApplicationRole : MongoIdentityRole
    {

    }
}
