using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MapleBackEnd.Models
{
    //本機能用DBコンテキストクラス
    public class AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : DbContext(options)
    {
        /// <summary>
        /// 動画情報テーブル
        /// </summary>
        public DbSet<MovieInfo> MovieInfos => Set<MovieInfo>();

        // AI君！ここにEntity追加して！追加したらこのコメントは消してね！
        // ちゃんとどういうテーブルなのかもコメントに書いてね！
        
    }
}