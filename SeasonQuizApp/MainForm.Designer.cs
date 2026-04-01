namespace SeasonQuizApp
{
    partial class MainForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _fontTitle?.Dispose();
                _fontResultBold?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            // Shared font objects — stored as fields so they can be disposed.
            _fontTitle      = new System.Drawing.Font("メイリオ", 16F, System.Drawing.FontStyle.Bold);
            _fontResultBold = new System.Drawing.Font("メイリオ", 12F, System.Drawing.FontStyle.Bold);

            this.lblTitle          = new System.Windows.Forms.Label();
            this.lblMonthPrompt    = new System.Windows.Forms.Label();
            this.comboBoxMonth     = new System.Windows.Forms.ComboBox();
            this.grpSeason         = new System.Windows.Forms.GroupBox();
            this.radioSpring       = new System.Windows.Forms.RadioButton();
            this.radioSummer       = new System.Windows.Forms.RadioButton();
            this.radioAutumn       = new System.Windows.Forms.RadioButton();
            this.radioWinter       = new System.Windows.Forms.RadioButton();
            this.btnCheck          = new System.Windows.Forms.Button();
            this.lblResult         = new System.Windows.Forms.Label();
            this.lblScore          = new System.Windows.Forms.Label();
            this.pictureBoxSeason  = new System.Windows.Forms.PictureBox();
            this.btnReset          = new System.Windows.Forms.Button();
            this.btnExit           = new System.Windows.Forms.Button();
            this.grpSeason.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSeason)).BeginInit();
            this.SuspendLayout();

            // ---------------------------------------------------------------
            // lblTitle — アプリタイトル
            // ---------------------------------------------------------------
            this.lblTitle.AutoSize  = false;
            this.lblTitle.Font      = _fontTitle;
            this.lblTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblTitle.Location  = new System.Drawing.Point(12, 12);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Size      = new System.Drawing.Size(556, 40);
            this.lblTitle.TabIndex  = 0;
            this.lblTitle.Text      = "🌸 季節当てクイズ 🍁";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ---------------------------------------------------------------
            // lblMonthPrompt — 月選択ラベル
            // ---------------------------------------------------------------
            this.lblMonthPrompt.AutoSize  = true;
            this.lblMonthPrompt.Font      = new System.Drawing.Font("メイリオ", 10F);
            this.lblMonthPrompt.Location  = new System.Drawing.Point(20, 68);
            this.lblMonthPrompt.Name      = "lblMonthPrompt";
            this.lblMonthPrompt.Size      = new System.Drawing.Size(160, 20);
            this.lblMonthPrompt.TabIndex  = 1;
            this.lblMonthPrompt.Text      = "月を選んでください：";

            // ---------------------------------------------------------------
            // comboBoxMonth — 月選択コンボボックス
            // ---------------------------------------------------------------
            this.comboBoxMonth.DropDownStyle         = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMonth.Font                  = new System.Drawing.Font("メイリオ", 10F);
            this.comboBoxMonth.FormattingEnabled     = true;
            this.comboBoxMonth.Location              = new System.Drawing.Point(200, 64);
            this.comboBoxMonth.Name                  = "comboBoxMonth";
            this.comboBoxMonth.Size                  = new System.Drawing.Size(80, 28);
            this.comboBoxMonth.TabIndex              = 2;

            // ---------------------------------------------------------------
            // grpSeason — 季節選択グループボックス
            // ---------------------------------------------------------------
            this.grpSeason.Controls.Add(this.radioSpring);
            this.grpSeason.Controls.Add(this.radioSummer);
            this.grpSeason.Controls.Add(this.radioAutumn);
            this.grpSeason.Controls.Add(this.radioWinter);
            this.grpSeason.Font     = new System.Drawing.Font("メイリオ", 10F);
            this.grpSeason.Location = new System.Drawing.Point(20, 108);
            this.grpSeason.Name     = "grpSeason";
            this.grpSeason.Size     = new System.Drawing.Size(540, 64);
            this.grpSeason.TabIndex = 3;
            this.grpSeason.TabStop  = false;
            this.grpSeason.Text     = "季節を選んでください";

            // ---------------------------------------------------------------
            // radioSpring — 春
            // ---------------------------------------------------------------
            this.radioSpring.AutoSize = true;
            this.radioSpring.Font     = new System.Drawing.Font("メイリオ", 10F);
            this.radioSpring.Location = new System.Drawing.Point(20, 28);
            this.radioSpring.Name     = "radioSpring";
            this.radioSpring.Size     = new System.Drawing.Size(58, 24);
            this.radioSpring.TabIndex = 0;
            this.radioSpring.Text     = "🌸 春";

            // ---------------------------------------------------------------
            // radioSummer — 夏
            // ---------------------------------------------------------------
            this.radioSummer.AutoSize = true;
            this.radioSummer.Font     = new System.Drawing.Font("メイリオ", 10F);
            this.radioSummer.Location = new System.Drawing.Point(150, 28);
            this.radioSummer.Name     = "radioSummer";
            this.radioSummer.Size     = new System.Drawing.Size(58, 24);
            this.radioSummer.TabIndex = 1;
            this.radioSummer.Text     = "☀ 夏";

            // ---------------------------------------------------------------
            // radioAutumn — 秋
            // ---------------------------------------------------------------
            this.radioAutumn.AutoSize = true;
            this.radioAutumn.Font     = new System.Drawing.Font("メイリオ", 10F);
            this.radioAutumn.Location = new System.Drawing.Point(280, 28);
            this.radioAutumn.Name     = "radioAutumn";
            this.radioAutumn.Size     = new System.Drawing.Size(58, 24);
            this.radioAutumn.TabIndex = 2;
            this.radioAutumn.Text     = "🍁 秋";

            // ---------------------------------------------------------------
            // radioWinter — 冬
            // ---------------------------------------------------------------
            this.radioWinter.AutoSize = true;
            this.radioWinter.Font     = new System.Drawing.Font("メイリオ", 10F);
            this.radioWinter.Location = new System.Drawing.Point(410, 28);
            this.radioWinter.Name     = "radioWinter";
            this.radioWinter.Size     = new System.Drawing.Size(58, 24);
            this.radioWinter.TabIndex = 3;
            this.radioWinter.Text     = "❄ 冬";

            // ---------------------------------------------------------------
            // btnCheck — 答え合わせボタン
            // ---------------------------------------------------------------
            this.btnCheck.Font      = new System.Drawing.Font("メイリオ", 11F, System.Drawing.FontStyle.Bold);
            this.btnCheck.BackColor = System.Drawing.Color.SteelBlue;
            this.btnCheck.ForeColor = System.Drawing.Color.White;
            this.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheck.Location  = new System.Drawing.Point(200, 188);
            this.btnCheck.Name      = "btnCheck";
            this.btnCheck.Size      = new System.Drawing.Size(160, 40);
            this.btnCheck.TabIndex  = 4;
            this.btnCheck.Text      = "答え合わせ";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click    += new System.EventHandler(this.btnCheck_Click);

            // ---------------------------------------------------------------
            // lblResult — 正誤結果ラベル
            // ---------------------------------------------------------------
            this.lblResult.AutoSize  = false;
            this.lblResult.Font      = _fontResultBold;
            this.lblResult.Location  = new System.Drawing.Point(20, 240);
            this.lblResult.Name      = "lblResult";
            this.lblResult.Size      = new System.Drawing.Size(540, 36);
            this.lblResult.TabIndex  = 5;
            this.lblResult.Text      = string.Empty;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ---------------------------------------------------------------
            // lblScore — 得点ラベル
            // ---------------------------------------------------------------
            this.lblScore.AutoSize  = false;
            this.lblScore.Font      = new System.Drawing.Font("メイリオ", 10F);
            this.lblScore.ForeColor = System.Drawing.Color.DimGray;
            this.lblScore.Location  = new System.Drawing.Point(20, 282);
            this.lblScore.Name      = "lblScore";
            this.lblScore.Size      = new System.Drawing.Size(540, 24);
            this.lblScore.TabIndex  = 6;
            this.lblScore.Text      = "得点：0 点";
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ---------------------------------------------------------------
            // pictureBoxSeason — 季節画像
            // ---------------------------------------------------------------
            this.pictureBoxSeason.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxSeason.Location    = new System.Drawing.Point(130, 316);
            this.pictureBoxSeason.Name        = "pictureBoxSeason";
            this.pictureBoxSeason.Size        = new System.Drawing.Size(320, 200);
            this.pictureBoxSeason.SizeMode    = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSeason.TabIndex    = 7;
            this.pictureBoxSeason.TabStop     = false;

            // ---------------------------------------------------------------
            // btnReset — リセットボタン
            // ---------------------------------------------------------------
            this.btnReset.Font      = new System.Drawing.Font("メイリオ", 10F);
            this.btnReset.BackColor = System.Drawing.Color.DarkOrange;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Location  = new System.Drawing.Point(130, 530);
            this.btnReset.Name      = "btnReset";
            this.btnReset.Size      = new System.Drawing.Size(130, 36);
            this.btnReset.TabIndex  = 8;
            this.btnReset.Text      = "リセット";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click    += new System.EventHandler(this.btnReset_Click);

            // ---------------------------------------------------------------
            // btnExit — 終了ボタン
            // ---------------------------------------------------------------
            this.btnExit.Font      = new System.Drawing.Font("メイリオ", 10F);
            this.btnExit.BackColor = System.Drawing.Color.Gray;
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location  = new System.Drawing.Point(320, 530);
            this.btnExit.Name      = "btnExit";
            this.btnExit.Size      = new System.Drawing.Size(130, 36);
            this.btnExit.TabIndex  = 9;
            this.btnExit.Text      = "終了";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click    += new System.EventHandler(this.btnExit_Click);

            // ---------------------------------------------------------------
            // MainForm
            // ---------------------------------------------------------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(580, 582);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMonthPrompt);
            this.Controls.Add(this.comboBoxMonth);
            this.Controls.Add(this.grpSeason);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.pictureBoxSeason);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnExit);
            this.Font            = new System.Drawing.Font("メイリオ", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "MainForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "季節当てクイズ";
            this.Load           += new System.EventHandler(this.MainForm_Load);
            this.grpSeason.ResumeLayout(false);
            this.grpSeason.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSeason)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label          lblTitle;
        private System.Windows.Forms.Label          lblMonthPrompt;
        private System.Windows.Forms.ComboBox       comboBoxMonth;
        private System.Windows.Forms.GroupBox       grpSeason;
        private System.Windows.Forms.RadioButton    radioSpring;
        private System.Windows.Forms.RadioButton    radioSummer;
        private System.Windows.Forms.RadioButton    radioAutumn;
        private System.Windows.Forms.RadioButton    radioWinter;
        private System.Windows.Forms.Button         btnCheck;
        private System.Windows.Forms.Label          lblResult;
        private System.Windows.Forms.Label          lblScore;
        private System.Windows.Forms.PictureBox     pictureBoxSeason;
        private System.Windows.Forms.Button         btnReset;
        private System.Windows.Forms.Button         btnExit;

        // Font resources — disposed in Dispose(bool)
        private System.Drawing.Font _fontTitle;
        private System.Drawing.Font _fontResultBold;
    }
}
