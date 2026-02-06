# 設計書: Dinershow Reforged (ダイナーショー新生版)

## 1. プロジェクトビジョン
**コンセプト**: ジャイロ操作で遊ぶ、リズム＆ダイニング体験。
**ビジュアル目標**: **"Illumination Entertainment" 風スタイル** (例: ミニオンズ, マリオ映画)。
- **キーワード**: 鮮やか(Vibrant), バウンシー(Bouncy), 光沢感(Glossy), 表現力豊か(Expressive), 映画的ライティング, スカッシュ＆ストレッチ。
- **従来版との違い**: レトロ/8bitスタイルから脱却し、ハイファイなモダン3Dを目指す。

## 2. ゲーム仕様 (最新版)
ここをゲームルールの「正」とします。

###コアルール
- **ワン・ノート・ルール**: ノーツ（食べ物）は**一度に必ず1つ**しか出現しません。プレイヤーは特定のビートに合わせて回転し、それをキャッチします。
- **レーン**: 放射状に広がる5本のレーン (-90°, -45°, 0°, +45°, +90°)。
- **入力**:
    - **ジャイロ**: スマホを傾けることで、**ステージ全体（レーン）**が回転します。
    - **ゴール**: 落ちてくるノーツのレーンを、「画面真上 (0°)」の位置に合わせること。
- **成功条件**: ノーツが中心に到達した時点で、そのレーンが真上から **±15°以内** であれば成功（イート）。

## 3. AI駆動アセットパイプライン
コンテンツ制作の負担を減らすため、以下のツールを活用します。

### A. オーディオ & 音楽 ("譜面作り"からの解放)
- **生成**: **Suno** または **Udio**。
    - *理由*: "ショー"のテーマに合う、ボーカル入りの高品質な楽曲が生成できるため。
- **譜面作成 (Beatmaps)**:
    - *課題*: 手動で譜面を作るのは大変。
    - *解決策*: **オーディオ解析による自動生成**。
    - `SpectrumData` (周波数データ) を解析してビートを検出し、自動的にノーツを生成するシステムを実装済み。曲を入れるだけで遊べます。

### B. ビジュアル & 3D
- **コンセプトアート**: **Midjourney v6** / **DALL-E 3**。
    - プロンプトの狙い: "Pixar/Illumination style dinosaur, vibrant lighting, subsurface scattering, 3d render, cute but mischievous".
- **3Dモデル (小道具/食べ物)**: **Meshy** または **CSM.ai**。
    - ハンバーガー、ステーキ、ケーキなど、レーンを流れてくる静的なオブジェクトに最適。
- **テクスチャ/マテリアル**: **Polycam** (PBR生成) または Unity Muse。
- **スカイボックス/背景**: **Blockade Labs Skybox AI**。
    - スタイライズされた360度のレストランやスタジアム背景を作成。

## 4. Unityプロジェクト構造 & アーキテクチャ
「スパゲッティコード」を防ぐため、スケーラブルな構成を採用します。

### ディレクトリ構造
```text
Assets/
├── _Project/               # 自作リソースは全てここに入れる（外部アセットと分ける）
│   ├── Scripts/
│   │   ├── Core/           # 起動処理, Service Locator
│   │   ├── Gameplay/       # LaneManager, GyroController, NoteLogic
│   │   ├── Audio/          # BeatDetection, MusicManager
│   │   └── UI/             # HUD, Menus
│   ├── Art/
│   │   ├── Models/         # FBX files
│   │   ├── Materials/      # URP Materials
│   │   ├── Shaders/        # Shader Graph
│   │   ├── Animations/     # Animator Controllers, Timelines
│   │   └── Rendering/      # Render Pipelines, Profiles, PostProcess
│   ├── Audio/
│   ├── Prefabs/
│   │   ├── Gameplay/       # ノーツ, プレイヤー, レーン
│   │   ├── UI/             # ポップアップ, HUD
│   │   └── VFX/            # パーティクル
│   └── Scenes/
├── ThirdParty/             # 外部アセット/プラグイン
```

### アセット命名・配置ルール (必須)
プロジェクトをきれいに保つため、新しいアセット作成時は以下を守ってください：
1.  **ディレクトリ**: 必ず `Assets/_Project/[Category]/[SubCategory]` の中に入れる。
2.  **命名**: `[ProjectName]_[Type]_[Name]` または `[Category]_[Name]`。

**例**:
-   **URP Asset**: `Assets/_Project/Art/Rendering/Dinershow_URP.asset`
-   **Volume Profile**: `Assets/_Project/Art/Rendering/Profiles/PP_Main_Eats.asset` (PP = PostProcess)
-   **Materials**: `Mat_Food_Burger` または `Dinershow_Mat_Floor`
-   **Prefabs**: `PF_Food_Burger`

### アーキテクチャパターン: **Service Locator / Manager Hub**
シングルトンの乱用を避け、中央のアクセスポイントを作ります。
- **GameService**: `ScoreManager`, `AudioAnalysisSystem`, `InputSystem` への参照を保持する親クラス。
- **イベント駆動**: `OnBeatDetected`, `OnNoteHit` などのイベントを発行し、各コンポーネントがそれを購読する形にする（毎フレームフラグチェックしない）。

## 5. クラス設計案 (洗練版)

### コアシステム
- `BeatConductor`:
    - オーディオ再生を管理。
    - 現在のビート/小節を計算。
    - `OnBeat` イベントを発行。
    - **AI機能**: リアルタイムFFT解析で音量スパイク（ビート）を検出し、譜面データがなくてもノーツを生成する。

- `GyroInputProvider`:
    - 入力を抽象化。「ステージ角度 (StageAngle)」を返す。
    - `Mathf.SmoothDamp` によるスムージングを行い、入力を重みのある「ジューシー」な挙動にする。

### ゲームプレイエージェント
- `DinoCharacter` (プレイヤー):
    - 見た目とリアクション担当（操作対象ではない）。
    - `OnNoteEat` → 「食べる」アニメーション再生。
    - `OnNoteMiss` → 「悲しむ/目を回す」アニメーション再生。
    
- `LaneDirector`:
    - 5本のレーンを管理。
    - `GyroInputProvider` の値に基づいてコンテナ全体を回転させる。
    - `BeatConductor` からの信号でノーツを生成する。

- `FoodNote`:
    - ノーツの見た目（ハンバーガー、ピザなどのPrefab）。
    - トレイル（軌跡）のエフェクトを持つ。
    - 中心距離と角度判定ロジックを持つ。

## 6. 次のステップ
1.  **環境構築**: ライティング強化のため **URP (Universal Render Pipeline)** に移行。[完了]
2.  **プロトタイプ Phase 1**: 「ジューシー」なジャイロ操作の実装（スムージング、バウンス）。[完了]
3.  **プロトタイプ Phase 2**: 自動ノーツ生成の実装。[完了]
