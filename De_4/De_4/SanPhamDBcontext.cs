using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace De_4
{
    internal class SanPhamDBcontext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-VSFK9PQ\SQLEXPRESS01;Database=QLSP;Integrated Security=True; Trust Server Certificate=True");
        }
        public DbSet<SanPham> sanphams { get; set; }
    }       
}
