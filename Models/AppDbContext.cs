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

        /// <summary>
        /// 戦闘テーブル
        /// </summary>
        public DbSet<Battle> Battles => Set<Battle>();

        /// <summary>
        /// キャラクタグループテーブル
        /// </summary>
        public DbSet<CharacterGroup> CharacterGroups => Set<CharacterGroup>();

        /// <summary>
        /// キャラクタテーブル
        /// </summary>
        public DbSet<Character> Characters => Set<Character>();

        /// <summary>
        /// キャラクタ効果テーブル
        /// </summary>
        public DbSet<Effect> Effects => Set<Effect>();

        /// <summary>
        /// フィールド効果テーブル
        /// </summary>
        public DbSet<FieldEffect> FieldEffects => Set<FieldEffect>();

        /// <summary>
        /// 操作履歴テーブル
        /// </summary>
        public DbSet<OperationHistory> OperationHistories => Set<OperationHistory>();
    }
}