using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MapleBackEnd.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<MovieInfo> MovieDnses {get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"ここに接続文字列を書こう　直接は書いちゃダメだぞ！"
            );
        }
    }
}