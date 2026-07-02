using System.Xml.Linq;

namespace Pharmacy.Models
{
    public class Manufacturers
    {
        //Id
        public int Id { get; set; }
        //  Name
        public string Name { get; set; }

        //Phone
        public string phone { get; set; }
        // related Medicines
        public ICollection<Medicines> Medicines { get; set; }
       
    }
}
