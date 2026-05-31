using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories
{
    public interface IKullaniciRepository : IRepository<Kullanici>
    {
        bool login(string Eposta, string Parola);
    }
}
