using MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories;
using MUSTAFABAYRAM.EntityLayer.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseModel
    {
        protected readonly AppDbContext context;
        public Repository(AppDbContext context)
        {
            this.context = context;
        }

        public T Add(T item)
        {
            return context.Set<T>().Add(item);
        }

        public virtual IQueryable<T> GetAll()
        {
            return context.Set<T>().AsNoTracking();
        }

        public T GetItem(int id)
        {
            return context.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        public void Remove(int id)
        {
            var item = context.Set<T>().FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                context.Set<T>().Remove(item);
            }
        }

        public void Update(T item)
        {
            var id = (int)item.GetType().GetProperty("Id").GetValue(item);
            var local = context.Set<T>().Local.FirstOrDefault(x => x.Id == id);
            if (local != null)
            {
                context.Entry(local).State = EntityState.Detached;
            }

            context.Set<T>().Attach(item);
            context.Entry(item).State = EntityState.Modified;

        }
    }
}
