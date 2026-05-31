using MUSTAFABAYRAM.DatabaseAccessLayer;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.BusinessLayer
{
    public class PersonelManager
    {

        private readonly UnitOfWork unitOfWork;


        public PersonelManager()
        {
            this.unitOfWork = new UnitOfWork();
        }

        public List<Personel> ToList()
        {
            return unitOfWork.PersonelRepository.GetAll().ToList();
        }

        public Personel Insert(Personel item)
        {
            unitOfWork.PersonelRepository.Add(item);
            unitOfWork.SaveChanges();
            return item;
        }


        public int update(Personel item)
        {
            unitOfWork.PersonelRepository.Update(item);
            return unitOfWork.SaveChanges();
        }


        public int delete(int id)
        {
            unitOfWork.PersonelRepository.Remove(id);
            return unitOfWork.SaveChanges();
        }


    }
}
