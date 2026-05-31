using MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer.Repositories
{
    public class PersonelRepository : Repository<Personel>, IPersonelRepository
    {
        public PersonelRepository(AppDbContext context) : base(context)
        {
        }
    }
}
