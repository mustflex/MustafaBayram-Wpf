using MUSTAFABAYRAM.EntityLayer.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.EntityLayer
{

    public enum Cinsiyetler
    {
        Erkek,
        Kadın
    }

    public class Personel : BaseModel
    {
        public string Ad {  get; set; }
        public string Soyad {  get; set; }
        public int DepartmanId {  get; set; }
        [ForeignKey("DepartmanId")]
        public virtual Departman Departman { get; set; }
        public Cinsiyetler Cinsiyet { get; set; }
        public DateTime IseGirisTarih {  get; set; }
        public decimal Maas {  get; set; }

    }
}
