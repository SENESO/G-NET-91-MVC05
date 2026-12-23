using GymManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        protected readonly GymDbContext DbContext;
        protected readonly DbSet<TEntity> DbSet;

        public GenericRepository(GymDbContext dbContext)
        {
            DbContext = dbContext;
            DbSet = dbContext.Set<TEntity>();
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return DbSet.AsNoTracking().ToList();
        }

        public virtual TEntity? GetById(int id)
        {
            return DbSet.Find(id);
        }

        public void Add(TEntity entity) => DbSet.Add(entity);
        public void Update(TEntity entity) => DbSet.Update(entity);
        public void Delete(TEntity entity) => DbSet.Remove(entity);
        public int SaveChanges() => DbContext.SaveChanges();
    }
}
