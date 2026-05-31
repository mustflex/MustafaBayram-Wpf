using Microsoft.VisualBasic;
using MUSTAFABAYRAM.EntityLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.DatabaseAccessLayer
{
    public class AppDbContext : DbContext
    {
        public DbSet<Departman> Departmanlar { get; set; }
        public DbSet<Kullanici>Kullanicilar { get; set; }
        public DbSet<Personel> Personeller { get; set; }

        public AppDbContext() : base("MUSTAFABAYRAM_DB")
        {
            Database.SetInitializer(new MyDatabaseInitializer());
        }

    }

    public class MyDatabaseInitializer : CreateDatabaseIfNotExists<AppDbContext>
    {
        protected override void Seed(AppDbContext context)
        {
            context.Kullanicilar.Add(new Kullanici { Eposta = "admin@gmail.com", Parola = "123"});
            context.SaveChanges();
            base.Seed(context);
        }
    }
}
