using System.Collections.Generic;
using System.Collections.ObjectModel;
using SeasonQuizApp.Models;

namespace SeasonQuizApp.Services
{
    /// <summary>
    /// 月→季節の判定と、季節ごとのメディア情報を管理するサービスクラス。
    /// 季節の定義や月の割り当てを変更したい場合はこのクラスを編集してください。
    /// </summary>
    public static class SeasonService
    {
        // --- 季節データの定義 ---
        // 画像・音声ファイルは実行ファイルと同じフォルダに置いてください。
        private static readonly IReadOnlyDictionary<string, SeasonInfo> Seasons =
            new ReadOnlyDictionary<string, SeasonInfo>(
                new Dictionary<string, SeasonInfo>
                {
                    { "春", new SeasonInfo("春", "spring.jpeg", "spring.mp3") },
                    { "夏", new SeasonInfo("夏", "summer.jpeg", "summer.mp3") },
                    { "秋", new SeasonInfo("秋", "autumn.jpeg", "autumn.mp3") },
                    { "冬", new SeasonInfo("冬", "winter.jpeg", "winter.mp3") },
                });

        /// <summary>
        /// 1〜12 の月番号を返します（ComboBox の初期化に使用）。
        /// </summary>
        public static IEnumerable<int> GetMonths()
        {
            for (int m = 1; m <= 12; m++)
                yield return m;
        }

        /// <summary>
        /// 月番号から季節名を返します。
        ///   3〜5月  → 春
        ///   6〜8月  → 夏
        ///   9〜11月 → 秋
        ///   それ以外 → 冬
        /// </summary>
        public static string GetSeasonName(int month)
        {
            if (month >= 3 && month <= 5)  return "春";
            if (month >= 6 && month <= 8)  return "夏";
            if (month >= 9 && month <= 11) return "秋";
            return "冬";
        }

        /// <summary>
        /// 季節名に対応する <see cref="SeasonInfo"/> を返します。
        /// 存在しない名前が渡された場合は null を返します。
        /// </summary>
        public static SeasonInfo GetSeasonInfo(string seasonName)
        {
            return Seasons.TryGetValue(seasonName, out SeasonInfo info) ? info : null;
        }
    }
}
