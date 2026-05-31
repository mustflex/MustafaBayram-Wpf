using MUSTAFABAYRAM.DatabaseAccessLayer.Repositories;
using MUSTAFABAYRAM.DatabaseAccessLayer.Repositories.BaseRepositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer
{
    public class UnitOfWork
    {
        private readonly AppDbContext context;
        private IKullaniciRepository _KullaniciRepo;
        private IPersonelRepository _PersonelRepo;
        private IDepartmanRepository _DepartmanRepo;

        public IKullaniciRepository KullaniciRepository => _KullaniciRepo ?? (_KullaniciRepo = new KullaniciRepository(context));
        public IPersonelRepository PersonelRepository => _PersonelRepo ?? (_PersonelRepo = new PersonelRepository(context));
        public IDepartmanRepository DepartmanRepository => _DepartmanRepo ?? (_DepartmanRepo = new DepartmanRepository(context));

        public UnitOfWork() { this.context = new AppDbContext(); }
        public int SaveChanges() => context.SaveChanges();
        public DbContextTransaction BeginTransaction() => context.Database.BeginTransaction();

    }
}
