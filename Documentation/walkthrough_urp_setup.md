# 手順書: URP & オーディオセットアップ

## 1. URPセットアップ (Illumination風ビジュアル)
スクリプトでは自動化できないため、以下の手動設定をお願いします。

1.  **URPのインストール**:
    -   Window > Package Manager > Unity Registry > Universal RP > Install からインストール。
2.  **URPアセットの作成**:
    -   Projectウィンドウで `Assets/_Project/Art/Rendering/` を右クリック > Create > Rendering > URP Asset (with Universal Renderer)。
    -   名前は **`Dinershow_URP`** に設定。
    -   Edit > Project Settings > Graphics > Scriptable Render Pipeline Settings に、今作ったアセットを割り当て。
    -   (念のため) Quality設定のRendering項目も空になっているか、同じものがセットされているか確認。
3.  **ポストプロセス (映画風の見た目)**:
    -   Hierarchyで右クリック > **Volume** > **Global Volume** を作成。
    -   作成したオブジェクトのInspectorで:
        -   **Profile** 欄の右にある **New** ボタンをクリック（ファイルは `Assets/_Project/Art/Rendering/Profiles/PP_MainGame` にリネーム＆移動推奨）。
        -   **Add Override** > **Post-processing** > **Bloom** を追加。
            -   Threshold: `0.9`, Intensity: `1` 程度に設定。
        -   **Add Override** > **Post-processing** > **Tonemapping** を追加。
            -   Mode: **ACES** に設定。
    -   **重要**: **Main Camera** を選択し、Inspectorの **Rendering** > **Post Processing** にチェックを入れる。

## 2. 音ゲー部分のシーン構築

1.  **オーディオシステムの作成**:
    -   空のGameObjectを作成し、名前を **`AudioSystem`** に。
    -   AudioSource コンポーネントを追加（好きな音楽クリップをセットし、Loopをオンに）。
    -   `BeatConductor.cs` スクリプトをアタッチ。
2.  **イベントの接続**:
    -   `BeatConductor` の Inspector にある `OnBeatDetected ()` を探す。
    -   (+) ボタンを押し、Hierarchyにある **`StagePivot`** (LaneDirectorがついているオブジェクト) をドラッグ＆ドロップ。
    -   Function から `LaneDirector` > `OnBeat` を選択。
3.  **LaneDirector の設定**:
    -   **Note Prefab**: 
        -   CubeやSphereを作成し、`FoodNote.cs` をアタッチ。
        -   `PF_Food_Note` という名前でPrefab化して **`Assets/_Project/Prefabs/Gameplay/`** に保存（元のオブジェクトは削除）。
        -   これを `LaneDirector` の Note Prefab 欄にセット。
    -   **Center Point**: 
        -   `(0, 0, 0)` に空のGameObjectを作成し、名前を **`CenterPoint`** に。
        -   これを `LaneDirector` の Center Point 欄にセット。

## 3. 動作確認
-   再生ボタンを押す。
-   音楽が流れ始める。
-   ビート（ドラムなどの音）に合わせて、ノーツが生成され、中心に向かって飛んでくることを確認。
-   矢印キー（またはスマホ実機なら傾き）でレーンが回転することを確認。
