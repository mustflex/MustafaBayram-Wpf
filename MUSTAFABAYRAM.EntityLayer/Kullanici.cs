using MUSTAFABAYRAM.EntityLayer.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.EntityLayer
{
    public class Kullanici : BaseModel
    {
        public string Eposta {  get; set; }
        public string Parola { get; set; }
    }
}
