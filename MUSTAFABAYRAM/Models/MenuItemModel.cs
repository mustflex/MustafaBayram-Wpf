using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MUSTAFABAYRAM.Models
{
    public class MenuItemModel
    {
        public int Id { get; set; }
        public PackIconKind Icon { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public Type TargetType { get; set; }
    }
}
