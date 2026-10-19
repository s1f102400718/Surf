using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MapParts;

// surf_utopia 風。序盤 2 区間は beginner 寄り、区間 3〜5 でランプから飛び出して空白を越える。試遊して直す数値はここに並べる
public static class UtopiaMap
{
    const float FaceWidth = 512f;        // 区間 1・3 の屋根の面の幅
    const float NarrowWidth = 384f;      // 区間 2 の細い屋根
    const float WideWidth = 768f;        // 着地側の屋根の面の幅（受けを広く）
    const float RampLength = 1536f;
    const float LongRampLength = 2048f;  // 速度を溜める長い屋根
    const float StartSize = 512f;
    const float StartGap = 128f;         // スタート台の端から最初のランプまで
    const float Gap = 256f;              // 区間どうしの Z 方向のすき間
    const float Jump1Gap = 640f, Jump2Gap = 832f;   // ジャンプ区間の空白（下に何もない）。届かなければここを直す
    const float LaunchSpeed = 700f;      // 飛び出す時の +Z 速度の想定
    const float Gravity = 800f;
    const float JumpMargin = 256f;       // 想定より遅く飛んでも着地面に届くよう、さらに下げる量
    const float GoalDrop = 192f;         // 最後の屋根の下端からゴール台の上面まで
    const float GoalSize = 1024f;
    const float ZoneMargin = 128f;

    // 区間 1〜3 の屋根の稜線の高さ。区間 4・5 は空白を越える落下量から決める
    const float Seg1Y = -256f, Seg2Y = -768f, Seg3Y = -1280f;

    // 空白 gap を LaunchSpeed で越える間に落ちる高さ + 余裕。着地側の稜線をこれだけ下げる
    static float JumpDrop(float gap) => Gravity / 2 * (gap / LaunchSpeed) * (gap / LaunchSpeed) + JumpMargin;

    const float StartOffsetX = 24f;   // 棟の真上だと直進で釣り合って不安定になるので、+X 面側へずらして直進で面に乗せる

    public static MapData Create()
    {
        var blocks = new List<Block>();
        var cps = new List<Checkpoint>();

        // スタート台（上面 y=0）。+Z の端から飛び降りる
        blocks.Add(Box(BlockType.Floor, new Vector3(0, -16, 0), new Vector3(StartSize, 32, StartSize)));
        float z = StartSize / 2 + StartGap;

        // 1: 正面の長い屋根
        Roof(blocks, new Vector3(0, Seg1Y, z + LongRampLength / 2), LongRampLength, FaceWidth);
        cps.Add(Cp(z, FaceWidth + ZoneMargin, Seg1Y, Seg1Y - FaceWidth * Sin, Hover(0, Seg1Y, z)));
        z += LongRampLength + Gap;

        // 2: 細い屋根
        Roof(blocks, new Vector3(0, Seg2Y, z + RampLength / 2), RampLength, NarrowWidth);
        cps.Add(Cp(z, NarrowWidth + ZoneMargin, Seg2Y, Seg2Y - NarrowWidth * Sin, Hover(0, Seg2Y, z)));
        z += RampLength + Gap;

        // 3: 飛び出し用の長い屋根。終端から空白へ飛ぶ
        Roof(blocks, new Vector3(0, Seg3Y, z + LongRampLength / 2), LongRampLength, FaceWidth);
        cps.Add(Cp(z, FaceWidth + ZoneMargin, Seg3Y, Seg3Y - FaceWidth * Sin, Hover(0, Seg3Y, z)));
        z += LongRampLength + Jump1Gap;

        // 4: ジャンプ 1 の着地。幅広の屋根で受け、そのまま速度を溜めてジャンプ 2 へ飛ぶ。ゾーンは弧の着く区間の頭
        float seg4Y = Seg3Y - JumpDrop(Jump1Gap);
        Roof(blocks, new Vector3(0, seg4Y, z + LongRampLength / 2), LongRampLength, WideWidth);
        cps.Add(Cp(z, WideWidth + ZoneMargin, seg4Y, seg4Y - WideWidth * Sin, Hover(0, seg4Y, z)));
        z += LongRampLength + Jump2Gap;

        // 5: ジャンプ 2 の着地
        float seg5Y = seg4Y - JumpDrop(Jump2Gap);
        Roof(blocks, new Vector3(0, seg5Y, z + RampLength / 2), RampLength, WideWidth);
        cps.Add(Cp(z, WideWidth + ZoneMargin, seg5Y, seg5Y - WideWidth * Sin, Hover(0, seg5Y, z)));
        z += RampLength + Gap;

        // ゴール台。ゾーンは上に高く取り、飛び越しても拾う
        var goalCenter = new Vector3(0, seg5Y - WideWidth * Sin - GoalDrop, z + GoalSize / 2);
        blocks.Add(Box(BlockType.Floor, goalCenter + Vector3.down * 16, new Vector3(GoalSize, 32, GoalSize)));

        return new MapData {
            name = "surf_utopia",
            startPos = new Vector3(StartOffsetX, 37, 0), startYaw = 0,   // 足元が床から 1 浮く
            start = new Checkpoint { center = new Vector3(0, 64, 0), size = new Vector3(StartSize, 128, StartSize) },
            goal = new Checkpoint { center = goalCenter + Vector3.up * ZoneHeadroom / 2, size = new Vector3(GoalSize, ZoneHeadroom, GoalSize) },
            checkpoints = cps, blocks = blocks,
            killY = blocks.Min(Bottom) - 500 };
    }
}
