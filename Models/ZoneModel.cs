using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class ZoneModel
    {
        //ZoneId, ZoneName, ZoneShortName, CountryId, IsActive, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate
        public uint ZoneId { get; set; }

        [Required(ErrorMessage = "Please enter name")]
        [StringLength(45, ErrorMessage = "Must be less than or equal {1} characters.")]
        public string ZoneName { get; set; }
        public string Polygon { get; set; }
        public string ZoneNameWithId { get; set; }

    
        [Required(ErrorMessage = "Please select country")]
        public uint CountryId { get; set; }

        //Common fields
        public bool IsActive { get; set; }
        public int OrderBy { get; set; }
        public uint CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public uint ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }

        //Not belongs to this table
        public string CountryName { get; set; }
        public uint RegionId { get; set; }
        public string RegionName { get; set; }
        //public List<CityModel> Cities { get; set; }

        public uint id { get; set; }
    }
}