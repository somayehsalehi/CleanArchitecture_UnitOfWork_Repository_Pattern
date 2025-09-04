using Application.Interfaces;
using Domain.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucure.Persistance.Common
{
    public class GenericRepository<TEntity> where TEntity : class, IBaseEntity
    {
        private readonly ApplicationDbContext _context;
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public void Add(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
        }
        public void Delete(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }
        public TEntity Find(int id)
        {
            return _context.Set<TEntity>().Find(id);
        }
        public void Update(TEntity entity)
        {

            _context.Set<TEntity>().Attach(entity);
            _context.Set<TEntity>().Entry(entity).State = EntityState.Modified;
        }
    }
}
