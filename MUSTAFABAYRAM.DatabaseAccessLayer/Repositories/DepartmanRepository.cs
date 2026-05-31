using MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer.Repositories
{
    public class DepartmanRepository : Repository<Departman>, IDepartmanRepository
    {
        public DepartmanRepository(AppDbContext context) : base(context)
        {
        }
    }
}
