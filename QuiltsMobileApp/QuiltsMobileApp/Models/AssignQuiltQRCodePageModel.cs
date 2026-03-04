using System.Collections.Generic;

namespace QuiltsMobileApp.Models
{
    public class QuiltPalletforAssign
    {
        public string orderNumber { get; set; }
        public List<int> quiltIds { get; set; }
        public List<int> palletIds { get; set; }
    }
}
