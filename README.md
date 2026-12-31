# Invader Game — Component-based Game Framework

C++とSDL2を用いて、ActorとComponentを中心としたゲーム開発基盤を自作し、その上で2Dシューティングゲームを制作しました。

<!-- 動作動画を撮影したら、この位置にGitHubの動画URLを追加してください。 -->

## 制作概要

| 項目 | 内容 |
| --- | --- |
| 制作期間 | 2026年6月〜7月 |
| 制作形態 | 個人開発 |
| 使用技術 | C++17 / SDL2 / SDL2_image / SDL2_ttf / CMake |
| 担当 | ゲーム基盤の設計・実装、ゲームロジックの実装 |

## 制作目的

ゲームエンジンが提供するオブジェクト管理や入力・更新・描画の仕組みを理解するため、既存のゲームエンジンに依存せず、小規模なゲーム開発基盤を実装しました。描画や移動などの機能をコンポーネントとして分離し、複数のオブジェクトで再利用できる構造を目指しました。

## 実装機能

- ActorとComponentによるオブジェクトの構成・更新
- 入力、スプライト描画、移動、円形の衝突判定
- プレイヤーの左右移動と弾の発射、発射間隔の制御
- 敵の移動・反転・下降、弾との衝突、スコア加算
- ステージに応じた敵の数と速度の変更

## 技術的な工夫

### 1. Actor / Componentによる機能の分離

Actorをゲーム内のオブジェクトの基盤とし、入力・描画・移動・衝突判定を別々のComponentとして管理します。例えばPlayerはSpriteComponentとInputComponentを、EnemyはSpriteComponent、MoveComponent、CircleComponentを組み合わせています。

```mermaid
flowchart TD
    G[Game] -->|アクター管理| A[Actor]
    A -->|コンポーネント管理| C[Component]
    C --> S[SpriteComponent]
    C --> I[InputComponent]
    C --> M[MoveComponent]
    C --> H[CircleComponent]
    A -->|派生例| P[Player]
    A -->|派生例| E[Enemy]
```

Componentは更新順序に従って登録し、Actorの更新時に順番に処理します。Actor固有の処理はUpdateActorに分離しています。

### 2. ゲームループとライフサイクル管理

Gameクラスで入力、更新、描画の流れを管理します。Actorの更新中に生成されたActorは一時リストに保持し、更新完了後に通常のリストへ追加します。削除対象のActorも更新後にまとめて解放し、更新処理中にリストの構造が変化することを避けています。

### 3. ゲームロジックと基盤の分離

SpawnManagerでステージごとの敵の生成条件を管理し、Enemyの移動にはMoveComponentを利用しています。敵と弾の衝突判定ではCircleComponentを利用します。

## 操作方法

| 入力 | 操作 |
| --- | --- |
| A / D | 左右移動 |
| Space | 弾の発射 |
| Esc | 終了 |

## ビルド方法（macOS）

C++コンパイラ、CMake、SDL2関連ライブラリが必要です。Homebrewを利用する場合の手順例です。

```bash
brew install cmake sdl2 sdl2_image sdl2_ttf
git clone https://github.com/takashi1003828/invadergame.git
cd invadergame
# 設定ファイルが CmakeLists.txt の場合は CMakeLists.txt に改名
cmake -S . -B build
cmake --build build
cd build
./Invader
```

アセットの相対パスを解決するため、実行時の作業ディレクトリはbuildとします。

## 今後の課題

- Actorの所有権をより明確にし、メモリ管理を改善する。
- 敵が全Actorを探索する衝突判定やスコア通知を見直し、依存関係を減らす。
- 更新処理や衝突判定を独立してテストしやすい設計にする。

<!-- 参考にした書籍・記事、使用アセットの出典と利用条件を確認して追記してください。 -->
