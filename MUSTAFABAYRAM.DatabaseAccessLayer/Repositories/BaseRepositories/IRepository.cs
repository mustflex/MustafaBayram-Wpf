using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories
{
    public interface IRepository<T>
    {
        IQueryable<T> GetAll();
        T GetItem(int id);
        T Add (T item);
        void Remove (int id);
        void Update(T item);
            
    }
}
