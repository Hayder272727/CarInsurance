using System;

namespace CarInsurance.Models
{
    public partial class Insuree
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }          // ✅ أضفناها

        public DateTime DateOfBirth { get; set; }

        public int CarYear { get; set; }
        public string CarMake { get; set; }
        public string CarModel { get; set; }

        public bool DUI { get; set; }
        public int SpeedingTickets { get; set; }

        public bool FullCoverage { get; set; }     // ✅ أضفناها

        public decimal Quote { get; set; }
    }
}
