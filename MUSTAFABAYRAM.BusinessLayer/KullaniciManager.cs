using MUSTAFABAYRAM.DatabaseAccessLayer;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.BusinessLayer
{
    public class KullaniciManager
    {

        private readonly UnitOfWork unitOfWork;


        public KullaniciManager()
        {
            this.unitOfWork = new UnitOfWork();
        }

        public bool login(string Eposta, string Parola)
        {
            return unitOfWork.KullaniciRepository.login(Eposta, Parola);
        }

        public List<Kullanici> ToList()
        {
            return unitOfWork.KullaniciRepository.GetAll().ToList();
        }

        public Kullanici Insert(Kullanici item)
        {
            unitOfWork.KullaniciRepository.Add(item);
            unitOfWork.SaveChanges();
            return item;
        }


        public int update(Kullanici item)
        {
            unitOfWork.KullaniciRepository.Update(item);
            return unitOfWork.SaveChanges();
        }


        public int delete(int id)
        {
            unitOfWork.KullaniciRepository.Remove(id);
            return unitOfWork.SaveChanges();
        }


    }
}
