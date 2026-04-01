# portfolio_UIUX — 季節当てクイズアプリ (SeasonQuizApp)

月を選んで季節を当てる C# Windows フォームアプリです。

## 機能
- 月（1〜12月）を選択し、対応する季節（春・夏・秋・冬）を答えるクイズ
- 正解 / 不正解の表示とスコア集計
- 正解の季節に対応した**画像表示**と**BGM 再生**
- リセットボタン（入力・表示のクリア）
- 終了ボタン

## ディレクトリ構成

```
SeasonQuizApp/
├── SeasonQuizApp.csproj        # プロジェクトファイル（.NET Framework 4.8）
├── Program.cs                  # エントリポイント
├── MainForm.cs                 # UI イベントハンドラ
├── MainForm.Designer.cs        # フォームレイアウト（自動生成形式）
├── Models/
│   └── SeasonInfo.cs           # 季節データモデル（名前・画像・音声パス）
├── Services/
│   ├── SeasonService.cs        # 月→季節判定ロジック
│   └── Audio/
│       ├── IAudioPlayer.cs     # 音声プレーヤーインターフェース
│       └── WmpAudioPlayer.cs   # WMP を使った MP3 再生実装
├── Properties/
│   └── AssemblyInfo.cs
└── Resources/
    └── README.txt              # 必要な画像・音声ファイルの説明
```

## セットアップ

1. **Visual Studio 2022**（または 2019）で `SeasonQuizApp.sln` を開く
2. `SeasonQuizApp/Resources/README.txt` に記載のファイルをビルド出力フォルダ
   （`bin\Debug\`）に配置する
3. F5 でビルド＆実行

## 拡張ポイント

| やりたいこと | 変更箇所 |
|---|---|
| 季節の月割り当てを変える | `Services/SeasonService.cs` の `GetSeasonName()` |
| 画像・音声ファイル名を変える | `Services/SeasonService.cs` の `Seasons` ディクショナリ |
| 音声プレーヤーを差し替える | `IAudioPlayer` を実装した新クラスを作り `MainForm.cs` のコンストラクタで指定 |
| UI レイアウトを変える | `MainForm.Designer.cs` |
| 新しい季節・選択肢を追加する | `SeasonInfo.cs` + `SeasonService.cs` + `MainForm.Designer.cs` |