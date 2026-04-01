using System;
using System.IO;

namespace SeasonQuizApp.Services.Audio
{
    /// <summary>
    /// Windows Media Player（WMPlayer.OCX）を使った音声再生クラス。
    /// MP3・WAV など WMP がサポートする形式を再生できます。
    ///
    /// WMP がインストールされていない環境では自動的に無音で動作します
    /// （例外はキャッチされ、アプリはそのまま使用できます）。
    ///
    /// 別のプレーヤーに差し替える場合は <see cref="IAudioPlayer"/> を実装した
    /// 新しいクラスを作成し、MainForm のコンストラクタで指定してください。
    /// </summary>
    public sealed class WmpAudioPlayer : IAudioPlayer
    {
        // COM レジストリを参照して Windows Media Player を遅延バインドで取得します。
        // プロジェクトに COM 参照を追加しなくても動作します。
        private readonly dynamic _player;

        public WmpAudioPlayer()
        {
            try
            {
                Type wmpType = Type.GetTypeFromProgID("WMPlayer.OCX.7");
                if (wmpType != null)
                    _player = Activator.CreateInstance(wmpType);
            }
            catch
            {
                _player = null;
            }
        }

        /// <summary>
        /// 指定したファイルを再生します。
        /// ファイルが存在しない場合や WMP が利用できない場合は何もしません。
        /// </summary>
        public void Play(string filePath)
        {
            if (_player == null || !File.Exists(filePath)) return;
            try
            {
                _player.URL = Path.GetFullPath(filePath);
                _player.controls.play();
            }
            catch { /* 再生失敗時は無視 */ }
        }

        /// <summary>再生を停止します。</summary>
        public void Stop()
        {
            try { _player?.controls.stop(); }
            catch { /* 停止失敗時は無視 */ }
        }
    }
}
