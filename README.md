# Unity Shared Test

しんじゅ（Muse）のPCで作成した、GitHub共有の動作確認用Unityプロジェクトじゃ。

- Unity: 6000.3.30f1 (Unity 6.3 LTS)
- シーン: `Assets/Scenes/Main.unity`（回転するキューブと挨拶ログ）
- 大きいバイナリアセットは Git LFS で管理する（`.gitattributes` 参照）
- `Library/` など生成物は `.gitignore` で除外済み

## 開き方

1. Git LFS を入れておく（`git lfs install`）
2. このリポジトリを clone する
3. Unity Hub でフォルダを開く（初回は `Library/` の再生成に少し時間がかかる）
4. `Assets/Scenes/Main.unity` を開いて再生する
