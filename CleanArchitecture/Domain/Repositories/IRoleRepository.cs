using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IRoleRepository
    {
        public Role Find(int id);
        public void Update(Role role);
        public void Delete(Role role);
    }
}
