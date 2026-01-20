using UserMicroservice.Models;

namespace UserMicroservice.Repository
{
    public class UserRepository
    {
        private UserDbContext context;
        public UserRepository(UserDbContext context)
        {
            this.context = context;
            //thisis to test
        }
    }
}
