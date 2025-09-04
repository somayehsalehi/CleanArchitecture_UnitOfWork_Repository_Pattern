using Domain.Entities;
using Domain.Repositories;
using Infrastrucure.Persistance.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucure.Persistance.Repositories
{
    public class UserRepository(ApplicationDbContext dbContext) :GenericRepository<User>(dbContext), IUserRepository
    {
  
    }
}
