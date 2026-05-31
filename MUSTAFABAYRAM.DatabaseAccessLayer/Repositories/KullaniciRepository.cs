using MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer.Repositories
{
    public class KullaniciRepository : Repository<Kullanici>, IKullaniciRepository
    {
        public KullaniciRepository(AppDbContext context) : base(context)
        {
        }

        public bool login(string Eposta, string Parola)
        {

            return context.Kullanicilar.Any(x => x.Eposta == Eposta && x.Parola == Parola);
        }

    }
}
