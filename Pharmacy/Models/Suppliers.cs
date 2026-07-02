using System.Net;
using System.Xml.Linq;

namespace Pharmacy.Models
{
    public class Suppliers
    {
        
// Id
        public int Id { get; set; }
// Name
        public string Name { get; set; }
// Phone
        public string Phone { get; set; }
// Address
        public string Address { get; set; }
        // related Purchases
        public ICollection<Purchases> Purchases { get; set; } = new List<Purchases>();

    }
}
