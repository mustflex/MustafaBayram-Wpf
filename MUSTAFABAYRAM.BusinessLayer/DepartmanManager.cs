using MUSTAFABAYRAM.DatabaseAccessLayer;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.BusinessLayer
{
    public class DepartmanManager
    {

        private readonly UnitOfWork unitOfWork;


        public DepartmanManager()
        {
            this.unitOfWork = new UnitOfWork();
        }

        public List<Departman> ToList()
        {
            return unitOfWork.DepartmanRepository.GetAll().ToList();
        }

        public Departman Insert(Departman item)
        {
            unitOfWork.DepartmanRepository.Add(item);
            unitOfWork.SaveChanges();
            return item;
        }


        public int update(Departman item)
        {
            unitOfWork.DepartmanRepository.Update(item);
            return unitOfWork.SaveChanges();
        }


        public int delete(int id)
        {
            unitOfWork.DepartmanRepository.Remove(id);
            return unitOfWork.SaveChanges();
        }


    }
}
