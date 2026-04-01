using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SeasonQuizApp.Models;
using SeasonQuizApp.Services;
using SeasonQuizApp.Services.Audio;

namespace SeasonQuizApp
{
    /// <summary>
    /// 季節当てクイズのメインフォーム。
    /// UI イベントの処理と画面更新を担当します。
    /// ロジックは <see cref="SeasonService"/> に委譲しています。
    /// </summary>
    public partial class MainForm : Form
    {
        private int _score = 0;
        private readonly IAudioPlayer _audioPlayer;

        // ------------------------------------------------------------------
        // コンストラクタ
        // ------------------------------------------------------------------

        public MainForm()
        {
            InitializeComponent();
            // 音声プレーヤーの差し替えはここで行います。
            // 例: _audioPlayer = new SoundPlayerAudio(); // WAV専用の独自実装
            _audioPlayer = new WmpAudioPlayer();
        }

        // ------------------------------------------------------------------
        // フォームイベント
        // ------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            // ComboBox に月（1〜12）を追加する
            foreach (int month in SeasonService.GetMonths())
                comboBoxMonth.Items.Add(month.ToString());
        }

        // ------------------------------------------------------------------
        // ボタンイベント
        // ------------------------------------------------------------------

        /// <summary>「答え合わせ」ボタン — 正誤判定と画像・音声の表示</summary>
        private void btnCheck_Click(object sender, EventArgs e)
        {
            // 月の入力チェック
            if (comboBoxMonth.SelectedItem == null)
            {
                MessageBox.Show("月を選んでください！", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(comboBoxMonth.SelectedItem.ToString(), out int month))
            {
                MessageBox.Show("月の値が正しく取得できませんでした。", "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 季節の入力チェック
            string selectedSeason = GetSelectedSeason();
            if (selectedSeason == null)
            {
                MessageBox.Show("季節を選んでください！", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 正誤判定
            string correctSeason = SeasonService.GetSeasonName(month);
            if (selectedSeason == correctSeason)
            {
                lblResult.Text      = "✔ 正解！";
                lblResult.ForeColor = Color.ForestGreen;
                _score++;
            }
            else
            {
                lblResult.Text      = $"✘ 不正解… 正しくは「{correctSeason}」です";
                lblResult.ForeColor = Color.Crimson;
            }

            lblScore.Text = $"得点：{_score} 点";

            // 正解の季節に対応する画像と音声を表示・再生
            ShowSeasonMedia(correctSeason);
        }

        /// <summary>「リセット」ボタン — 入力・表示をすべてクリア</summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            _audioPlayer.Stop();

            comboBoxMonth.SelectedIndex = -1;
            radioSpring.Checked  = false;
            radioSummer.Checked  = false;
            radioAutumn.Checked  = false;
            radioWinter.Checked  = false;

            pictureBoxSeason.Image = null;
            lblResult.Text         = string.Empty;
        }

        /// <summary>「終了」ボタン — アプリを閉じる</summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            _audioPlayer.Stop();
            Close();
        }

        // ------------------------------------------------------------------
        // ヘルパーメソッド
        // ------------------------------------------------------------------

        /// <summary>選択されたラジオボタンから季節名を返します。未選択の場合は null。</summary>
        private string GetSelectedSeason()
        {
            if (radioSpring.Checked)  return "春";
            if (radioSummer.Checked)  return "夏";
            if (radioAutumn.Checked)  return "秋";
            if (radioWinter.Checked)  return "冬";
            return null;
        }

        /// <summary>
        /// 季節名に対応する画像を PictureBox に表示し、音声を再生します。
        /// ファイルが存在しない場合は画像を空にします（音声は無音）。
        /// </summary>
        private void ShowSeasonMedia(string seasonName)
        {
            SeasonInfo info = SeasonService.GetSeasonInfo(seasonName);
            if (info == null) return;

            // 画像の表示
            // 先に新しい画像を読み込んでから差し替えることで、
            // 読み込み失敗時に前の画像が破棄されないようにします。
            Image newImage = File.Exists(info.ImagePath)
                ? Image.FromFile(info.ImagePath)
                : null;

            Image prev = pictureBoxSeason.Image;
            pictureBoxSeason.Image = newImage;
            prev?.Dispose();

            // 音声の再生
            _audioPlayer.Play(info.AudioPath);
        }
    }
}
