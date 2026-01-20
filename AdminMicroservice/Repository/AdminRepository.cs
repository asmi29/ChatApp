using AdminMicroservice.Models;

namespace AdminMicroservice.Repository
{
    public class AdminRepository
    {
        private AdminDbContext context;
        public AdminRepository(AdminDbContext context) { 
            this.context=context;
        }
    }
}
