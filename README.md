# MEDUSA

**隠れながら進む2Dスクロールゲーム**<br>
メデューサの視線を避けながらゴールを目指す、開発中の2D横スクロールアクションゲームです。

メデューサは7〜10秒ごとに視線を向けます。敵に追われたとき、先へ逃げるか、敵を引きつけて自分だけ隠れるか。メデューサの視線は敵味方かかわらず石に変えます。
石になった敵を隠れ場所として使うのも戦略の1つ。

[操作方法](#操作方法) · [技術的な工夫](#技術的な工夫)

## プレイ動画・アニメーション
Procreateを使用してキャラクターのデザインからフレームアニメーションまで自作しました。Unityでは移動状態やアクションの変更をイベントで通知し、Animatorと連携してアニメーションを制御しています。<br>

* ゲーム画面(グレーボックス段階で開発中)

https://github.com/user-attachments/assets/228697d7-d54f-4292-83ea-c81f2cd82557

* アニメーション

https://github.com/user-attachments/assets/5e7f84de-8d48-4efc-b800-996c81ad6a4d

## 制作概要

| 項目 | 内容 |
| --- | --- |
| 制作形態 | 個人開発 |
| 開発環境 | Unity 6000.4.11f1 / C# / Unity Input System |
| 作画 | Procreate |
| 担当 | ゲーム設計、キャラクター制御、敵AI、ステージ制作、プレイヤーの作画・アニメーション |
| 収録内容 | [Stage1](Assets/Scenes/Stage1.unity)（開発中）、[動作検証用ステージ](Assets/Scenes/ProtoTypeStage.unity) |

## 制作目的

インターン先でのUnityの経験を活かして共通化やScriptableObjectによるステータスの管理、そして疎結合等を意識した設計でゲームを完成させることを目標に制作。
実装では、プレイヤーと敵の移動処理を共通化しながら、それぞれに固有の入力や行動を追加できる構成に取り組みました。

## 実装機能

- **プレイヤー** — ダッシュ、ジャンプ、スライディング、敵の掴み・投げ
- **敵AI** — 巡回、追跡、方向転換時の待機、プレイヤーの拘束、行動後の硬直
- **メデューサ** — 視線のカウントダウン、隠れ判定、石化、石化した敵の隠れ場所への切り替え
- **表示** — 手描きの待機・走り・上昇・落下・スライディング、クリア・失敗時のUI

## 技術的な工夫

### 1. 石化の判定と隠れ場所の有効化を分ける

敵が石化した瞬間に隠れ判定を有効にすると、同じ視線でも、敵とプレイヤーの処理順によって生存結果が変わる可能性があります。そこで、視線を受ける処理と、石化した敵を隠れ場所に切り替える処理を2段階に分けました。

```mermaid
flowchart TD
    A[視線タイマー終了] --> B[OnGaze を通知]
    B --> C{各キャラクターの中心が隠れ範囲内か}
    C -->|範囲内| D[石化を回避]
    C -->|範囲外| E[プレイヤーは失敗、敵は石化]
    D --> F[全対象の判定後に OnGazeCompleted を通知]
    E --> F
    F --> G[今回石化した敵の隠れ判定を有効化]
    F --> H[上限を超えた石像を古い順にプールへ返却]
```

[MedusaController](Assets/Scripts/GamePlay/Medusa/MedusaController.cs) が2つのイベントを順に発行します。[PetrifiedHideArea](Assets/Scripts/GamePlay/Hiding/PetrifiedHideArea.cs) は石化時に有効化を予約し、全対象の判定が終わってからColliderを有効にします。これにより、今回できた石像が身を守るのは次の視線からになります。

[PetrifiedEnemyManager](Assets/Scripts/GamePlay/Medusa/PetrifiedEnemyManager.cs) は石化順をキューで管理します。複数の敵が同時に石化しても、上限に収まるまで古い敵から [EnemyPool](Assets/Scripts/ObjectPool/EnemyPool.cs) に返します。

### 2. プレイヤー操作と敵AIで移動・衝突判定を共有する

[PlayerInputReader](Assets/Scripts/Entity/Input/PlayerInputReader.cs) はキー入力を、[EnemyInput](Assets/Scripts/Entity/Input/EnemyInput.cs) はAIの判断を、共通の `InputData` に変換します。[EntityPresenter](Assets/Scripts/Entity/EntityPresenter.cs) はその入力を受け、アクションの更新、速度計算、衝突判定、座標更新の順で処理します。

- [EntityMovement](Assets/Scripts/Entity/Move/EntityMovement.cs) では、足場を離れた直後のジャンプと着地直前の先行入力にそれぞれ猶予時間を設けました。ボタンを離すタイミングでジャンプの高さも変わります。
- [CollisionChecker](Assets/Scripts/Entity/Collision/CollisionChecker.cs) では、`Physics2D.BoxCast` で移動先の地形を調べ、実際に移動できる距離を求めます。

### 3. 移動とアクションを分け、状態の変化をアニメーションに反映する

スライディング中は速度が落ちるため、横方向の速度だけで表示を選ぶと、滑走の途中で走りや待機の絵に戻ってしまいます。そこで、移動状態と実行中のアクションを別々に管理しています。

[ActionController](Assets/Scripts/Entity/Action/ActionController.cs) は各アクションの開始条件を確認し、開始・継続・終了を管理します。[SlideAction](Assets/Scripts/Entity/Action/SlideAction.cs) は滑走中の減速と当たり判定の変更を担当し、時間切れや足場からの落下で終了すると、当たり判定を元に戻します。

[PlayerVisual](Assets/Scripts/Entity/Visual/PlayerVisual.cs) は移動とアクションの変更通知を購読し、Animatorに反映します。[スライディングの原画](Assets/Art/Characters/Player/Slide) は開始・滑走・復帰の各2枚に分け、滑走部分を繰り返せるようにしました。

## 操作方法

| キーボード入力 | 操作 |
| --- | --- |
| A / D または ← / → | 左右移動 |
| 左Shiftを押しながら移動 | ダッシュ |
| Space | ジャンプ。短く押すと低く跳ぶ |
| 地上で移動中に C | スライディング |
| 地上で敵の近くで F を長押し | 敵を掴む |
| 掴んだ後、F を押したまま左右入力 | 入力方向に敵を投げる |
| R | クリア・失敗後にリトライ |

隠れるためのボタンはありません。視線が来る瞬間に、プレイヤーの当たり判定の中心が隠れ場所の範囲に入っていれば石化を回避できます。

## 今後の課題

- スライディング中の方向転換や、落下・クリアとアクション終了が重なった際の表示を検証する。
- 敵の拘束・投げ・石化のアニメーションを整備し、行動の予兆と石像を利用できるタイミングを伝える。
- メデューサの開眼演出を加え、カウントダウンと背景の変化の両方から視線の発生を予測できるようにする。
