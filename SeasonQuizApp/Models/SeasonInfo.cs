namespace SeasonQuizApp.Models
{
    /// <summary>
    /// 季節ごとの情報（名前・画像パス・音声パス）を保持するモデルクラス。
    /// 新しい季節や地域の定義を追加するときはここを拡張してください。
    /// </summary>
    public class SeasonInfo
    {
        /// <summary>季節名（例: "春"）</summary>
        public string Name { get; }

        /// <summary>季節を表す画像ファイルのパス</summary>
        public string ImagePath { get; }

        /// <summary>季節を表す音声ファイルのパス</summary>
        public string AudioPath { get; }

        public SeasonInfo(string name, string imagePath, string audioPath)
        {
            Name      = name;
            ImagePath = imagePath;
            AudioPath = audioPath;
        }
    }
}
