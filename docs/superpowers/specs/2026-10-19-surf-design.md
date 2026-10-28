# Surf（CS 風サーフ）設計書

作成: 2026-10-19
対象: Unity 6000.6.5f1 / 3D / 個人プロジェクト（授業の提出物ではない）
場所: `~/UnityProjects/Surf`

## 目的・なぜ作るか

Counter-Strike の Surf（急斜面のランプに張り付き、空中で A/D とマウスの向きを合わせて加速しながら滑っていく遊び）を Unity 3D で再現する。
作者が一番気持ちいいと感じるのは**ストレイフで速度が伸びていく手触り**なので、そこを最優先する。
有名マップ surf_beginner と surf_utopia の「特徴的な区間を寄せた近似版」を、スタートからゴールまで滑り切れる状態にする。

## ゴール

1. Source エンジン風の空中加速（air strafe）と斜面の滑りが再現され、ランプの上でストレイフすると速度計の数値が伸びていく
2. surf_beginner 風・surf_utopia 風の 2 マップがあり、それぞれ最後まで滑り切れる
3. 落ちたら直前の区間の頭から再開できる（チェックポイント）

## やらないこと（non-goals）

- 本物のマップ形状（.bsp）の複製。「あの区間の作り」を記憶から寄せるだけ
- Web ビルド・Unity Play 公開（授業用ではないので PC 実行のみ）
- 音、マルチプレイ、リプレイ、ランキング、見た目の作り込み（マテリアルは単色でよい）
- 移動以外の操作（しゃがみ・武器・バニーホップの厳密な再現）

## 失敗条件（anti-goals）

- ランプに乗ったとき、面に沿う成分まで削られる・跳ねる・ガクつく（本家でも法線成分は落ちるので、それ以上に落ちるのが問題）
- ストレイフしても加速しない、または向きを変えなくても加速してしまう
- 落下後の復帰が面倒で試行回数が稼げない

## 決めたこと

### 単位と物理定数

- **1 Unity 単位 = 1 Hammer 単位**（Source のマップ寸法・速度定数をそのまま流用するため）
- Unity の `Physics.gravity` は (0, −`GameFlow.Gravity`, 0)。既定 700（CS の 800 より少し軽め）
- プレイヤーはカプセル 直径 32・高さ 72（Source の立ち姿勢）、目の高さ 64
- 既定値（Inspector で変更可）
  - `sv_airaccelerate` = 150（Surf サーバーの定番値）
  - 空中の wishspeed 上限 = 30
  - `sv_accelerate` = 5、`sv_friction` = 4、地上速度上限 = 250（通路やスタート台で歩く用。厳密さは不要）
  - ジャンプ初速 = 301.993（Source の `sqrt(2*800*57)`）
  - 地面とみなす最大傾斜 = 45°（これより急な面は「地面でない」＝空中扱い＝ランプ）
- カメラの far clip は 20000 程度（単位が大きいため）

### 移動の実装方針

- **第 1 案（まずこれで作る）**: Rigidbody（回転固定・摩擦 0・反発 0 の PhysicMaterial）＋ CapsuleCollider。毎 FixedUpdate で
  1. 足元に SphereCast / Raycast して接地判定（法線の傾き ≤ 45° なら接地）
  2. 接地中: 摩擦 → 地上加速（Source の `Friction` → `Accelerate`）
  3. 空中: `AirAccelerate`（wishdir への現在速度の射影 `currentspeed`、`addspeed = min(wishspeed,30) − currentspeed`、`accelspeed = min(airaccelerate * wishspeed * dt, addspeed)`、`velocity += accelspeed * wishdir`）
  4. 計算した速度を `rb.linearVelocity` に書き戻す。重力は PhysX に任せる
  - ランプとの衝突・滑りは PhysX の接触解決に任せる（反発 0 なので速度は面に沿って切られる＝Source の `ClipVelocity` 相当）
- **第 2 案（第 1 案で手触りが出なければ切り替える）**: Rigidbody を kinematic にして自前の collide-and-slide（`Rigidbody.SweepTest` → `ClipVelocity(overbounce 1.0)` を最大 4 回）。Source の `TryPlayerMove` の移植
- 切り替え判断（設計者の判断で数値化）: 第 1 案だけ作り、builder は第 2 案を先回りして作らない。ランプに斜めから入った直後の速度が、入射速度から法線成分を除いた理論値（`v − (v·n)n` の大きさ）の **95% 以上**残り、かつ面から離れる方向の跳ね上がりが出なければ合格。これを満たしたうえで作者が試遊して「気持ちよくない」と言った場合のみ第 2 案へ切り替える。計測は HUD の速度計と `Debug.Log` で十分
- ジャンプ: Space 押下中で接地していればジャンプ初速を与える（押しっぱなしで連続ジャンプ可。Surf のスタート台で使う）

### 入力・カメラ

- Input System（授業と同じ `Keyboard.current` / `Mouse.current` の直接参照でよい）
- W/A/S/D = 前後左右の wishdir（カメラのヨーのみ反映、ピッチは無視）
- マウス = 視点（ヨー・ピッチ。ピッチは ±89° で止める）。実行中はカーソルをロック。Esc でロック解除
- R = 直前のチェックポイントへ戻る。1 / 2 = マップ切替（シーン再読み込み）

### マップのデータ化

- ランプは **「位置・回転・寸法」を持つ箱（Cube プリミティブを変形したもの）** の並びとして表す。ランプの傾斜面は箱を Z 軸まわりに傾けて作る。V 字ランプは傾けた箱 2 つ
- 各マップは `MapData`（ScriptableObject）にブロック一覧とチェックポイント一覧を持ち、`MapBuilder` が起動時にシーンへ生成する。Inspector から数値を変えてすぐ試せることが目的
- ブロックの種類: `Ramp`（傾斜面）、`Floor`（通路・スタート台・ゴール台）、`Wall`（落下防止の壁。ただの箱で、壁に触れてジャンプできる等の独自メカニクスは無い）
- チェックポイント: `BoxCollider` の trigger。通過したら「現在のリスポーン地点＋向き」を更新
- 落下判定: Y が `killY`（マップごとに設定）を下回ったら最後のチェックポイントへ戻し、速度 0
- ゴール: trigger に入ったらタイマー停止、HUD に「CLEAR」と記録タイムを出す。R で最初から

### マップの内容（近似の方針）

**surf_beginner 風**
- 幅の広い片面ランプが連なる。左右のランプを乗り換えながら進む序盤、途中に平らな通路（休憩区間）、終盤に少し狭いランプ
- 区間数 5〜6、各区間の頭にチェックポイント
- ランプの傾斜は 60°前後、ランプ幅 ≥ 512

**surf_utopia 風**
- ランプで速度を溜めて飛び出し、離れた次のランプへ着地する「飛距離」の区間を含む
- 区間数 5〜6。序盤は beginner 寄り、中盤以降にジャンプ区間を 2 つ
- 落ちやすいので各区間のチェックポイントは必須

どちらも「本家のあの区間に似ている」と作者が感じられれば十分。正確な寸法は builder が調整してよい

### HUD

- 画面下中央に速度（水平速度の大きさ、整数 u/s）
- 画面上に経過タイム（スタート trigger 通過で開始）
- ゴール時に「CLEAR」とタイム
- Unity UI（uGUI）の Text 2〜3 個で十分

### プロジェクト構成（案）

```
Assets/
  Scripts/
    SurfMovement.cs   … 移動（air accelerate / friction / 接地判定）
    MouseLook.cs      … 視点
    MapData.cs        … ScriptableObject（ブロック・チェックポイント・killY）
    MapBuilder.cs     … MapData → シーン生成
    Checkpoint.cs / GoalZone.cs / StartZone.cs
    Hud.cs
    GameFlow.cs       … リスポーン・タイマー・マップ切替
  Maps/
    Beginner.asset, Utopia.asset
  Scenes/
    Surf.unity        … 1 シーン。起動時に MapData を読んで生成
```

## 制約

- Unity 6000.6.5f1（授業で入れたもの）。追加パッケージは Input System（既に入っている）以外は入れない。ProBuilder も使わない
- C# のスタイルは授業のスクリプト（`~/UnityProjects/UX03/Assets/PlayerJump.cs`）に寄せる。public フィールドで Inspector から調整、コメントは日本語
- 既存の授業プロジェクトは触らない。`~/UnityProjects/Surf` を新規作成

## builder に任せること

- 第 1 案の接地判定の具体的手法（SphereCast か複数 Raycast か）
- ランプ 1 枚ごとの正確な寸法・角度。上記の「方針」に沿っていれば調整自由
- HUD のフォントサイズ・配置
- MapData の細かいフィールド設計（ブロックを回転付き Transform として持つか、傾斜角と長さで持つか）
- エディタ上での動作確認手順（Play ボタンで試す以上の仕組みは不要）

## 進め方（優先順）

1. 空のシーン＋床 1 枚＋ランプ 1 枚で `SurfMovement` を作り、速度計で加速を確認する（ここが 8 割）
2. チェックポイント・落下復帰・HUD
3. MapData / MapBuilder に置き換え、surf_beginner 風を作る
4. surf_utopia 風を作る
