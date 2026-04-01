namespace SeasonQuizApp.Services.Audio
{
    /// <summary>
    /// 音声再生の抽象インターフェース。
    /// 音声プレーヤーを差し替えたい場合は、このインターフェースを実装した
    /// 新しいクラスを作成し、MainForm のコンストラクタで差し替えてください。
    /// </summary>
    public interface IAudioPlayer
    {
        /// <summary>指定したファイルを再生します。</summary>
        void Play(string filePath);

        /// <summary>再生を停止します。</summary>
        void Stop();
    }
}
