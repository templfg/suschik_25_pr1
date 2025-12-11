using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace suschik_25.ModelDB
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=ModelDB")
        {
        }

        public virtual DbSet<TableMotorcycles> TableMotorcycles { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TableMotorcycles>()
                .Property(e => e.Mark)
                .IsUnicode(false);

            modelBuilder.Entity<TableMotorcycles>()
                .Property(e => e.Model)
                .IsUnicode(false);

            modelBuilder.Entity<TableMotorcycles>()
                .Property(e => e.Photopath)
                .IsUnicode(false);
        }
    }
}
