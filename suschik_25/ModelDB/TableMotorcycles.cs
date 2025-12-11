namespace suschik_25.ModelDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TableMotorcycles
    {
        [StringLength(20)]
        public string Mark { get; set; }

        [StringLength(50)]
        public string Model { get; set; }

        public long? Price { get; set; }

        public int? HorsePower { get; set; }

        public int? Runout { get; set; }

        [StringLength(10)]
        public string Photopath { get; set; }

        public int id { get; set; }
    }
}
