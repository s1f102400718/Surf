using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// surf_beginner 風。+Z へ進み、区間ごとに下がっていく。試遊して直す数値はここに並べる
public static class BeginnerMap
{
    const float Tilt = 60f;              // ランプの傾き（45° を超えると地面扱いされず滑る）
    const float Thickness = 8f;          // ランプの板厚。屋根の稜線で高い側の端面が両脇の面から飛び出す量になる
    const float FaceWidth = 512f;        // ランプ面の幅
    const float NarrowWidth = 384f;      // 終盤の細い屋根
    const float RampLength = 1536f;
    const float LongRampLength = 2048f;  // 区間 4 の片面ランプ
    const float StartSize = 512f;
    const float StartGap = 128f;         // スタート台の端から最初のランプまで
    const float Gap = 256f;              // 区間どうしの Z 方向のすき間
    const float CorridorGap = 128f;      // 通路の端から区間 4 のランプまで（歩いて落ちる速さでも届く）
    const float TwinPeakX = 320f;        // 区間 2 の 2 本の屋根の稜線 X（±）。間に 128 の落とし穴
    const float OneSidedEdgeX = 128f;    // 区間 4 の片面ランプの上端 X（面が X=0 をまたぐように）
    const float CorridorWidth = 1280f, CorridorLength = 1024f, CorridorWallHeight = 128f;
    const float GoalSize = 1024f;
    const float RespawnLift = 64f;       // リスポーン位置をランプ上端から法線方向に浮かせる距離
    const float ZoneDepth = 128f, ZoneHeadroom = 800f, ZoneMargin = 128f;

    // 各区間の上端（屋根の稜線・片面ランプの上端・床の上面）の高さ。前の区間の下端より下に置く
    const float Seg1Y = -256f, Seg2Y = -768f, CorridorY = -1408f, Seg4Y = -1664f, Seg5Y = -2304f, GoalY = -2816f;

    static readonly float Sin = Mathf.Sin(Tilt * Mathf.Deg2Rad), Cos = Mathf.Cos(Tilt * Mathf.Deg2Rad);

    public static MapData Create()
    {
        var blocks = new List<Block>();
        var cps = new List<Checkpoint>();

        // スタート台（上面 y=0）。+Z の端から飛び降りる
        blocks.Add(Box(BlockType.Floor, new Vector3(0, -16, 0), new Vector3(StartSize, 32, StartSize)));
        float z = StartSize / 2 + StartGap;

        // 1: 正面の屋根
        Roof(blocks, new Vector3(0, Seg1Y, z + RampLength / 2), RampLength, FaceWidth);
        cps.Add(Cp(z, FaceWidth + ZoneMargin, Seg1Y, Seg1Y - FaceWidth * Sin, Hover(0, Seg1Y, z)));
        z += RampLength + Gap;

        // 2: 左右に並んだ屋根。乗り換えながら進む
        Roof(blocks, new Vector3(-TwinPeakX, Seg2Y, z + RampLength / 2), RampLength, FaceWidth);
        Roof(blocks, new Vector3(TwinPeakX, Seg2Y, z + RampLength / 2), RampLength, FaceWidth);
        cps.Add(Cp(z, 2 * (TwinPeakX + FaceWidth * Cos) + ZoneMargin, Seg2Y, Seg2Y - FaceWidth * Sin, Hover(-TwinPeakX, Seg2Y, z)));
        z += RampLength + Gap;

        // 3: 平らな通路で一息。両脇に低い壁
        float mid = z + CorridorLength / 2;
        blocks.Add(Box(BlockType.Floor, new Vector3(0, CorridorY - 16, mid), new Vector3(CorridorWidth, 32, CorridorLength)));
        foreach (var s in new[] { -1, 1 })
            blocks.Add(Box(BlockType.Wall, new Vector3(s * (CorridorWidth / 2 + 16), CorridorY + CorridorWallHeight / 2, mid), new Vector3(32, CorridorWallHeight, CorridorLength)));
        cps.Add(Cp(z, CorridorWidth, CorridorY, CorridorY - 32, new Vector3(0, CorridorY + 37, z + ZoneDepth / 2)));
        z += CorridorLength + CorridorGap;

        // 4: 片面の長いランプ（面は -X へ下る）
        Ramp(blocks, new Vector3(OneSidedEdgeX, Seg4Y, z + LongRampLength / 2), LongRampLength, FaceWidth, Tilt);
        cps.Add(Cp(z, CorridorWidth, Seg4Y, Seg4Y - FaceWidth * Sin, Hover(OneSidedEdgeX, Seg4Y, z)));
        z += LongRampLength + Gap;

        // 5: 幅を絞った屋根
        Roof(blocks, new Vector3(0, Seg5Y, z + RampLength / 2), RampLength, NarrowWidth);
        cps.Add(Cp(z, NarrowWidth + ZoneMargin, Seg5Y, Seg5Y - NarrowWidth * Sin, Hover(0, Seg5Y, z)));
        z += RampLength + Gap;

        // 6: ゴール台。ゾーンは上に高く取り、飛び越しても拾う
        var goalCenter = new Vector3(0, GoalY, z + GoalSize / 2);
        blocks.Add(Box(BlockType.Floor, goalCenter + Vector3.down * 16, new Vector3(GoalSize, 32, GoalSize)));

        return new MapData {
            name = "surf_beginner",
            startPos = new Vector3(0, 37, 0), startYaw = 0,   // 足元が床から 1 浮く
            start = new Checkpoint { center = new Vector3(0, 64, 0), size = new Vector3(StartSize, 128, StartSize) },
            goal = new Checkpoint { center = goalCenter + Vector3.up * ZoneHeadroom / 2, size = new Vector3(GoalSize, ZoneHeadroom, GoalSize) },
            checkpoints = cps, blocks = blocks,
            killY = blocks.Min(Bottom) - 500 };
    }

    static Block Box(BlockType type, Vector3 center, Vector3 size) => new Block { type = type, center = center, size = size };

    // 上面の高い側の辺（稜線）が edge を通るランプ 1 枚。tilt>0 なら高い辺は箱の +X 端、tilt<0 なら -X 端
    static void Ramp(List<Block> blocks, Vector3 edge, float length, float width, float tilt)
    {
        float hx = width / 2 * Cos - Thickness / 2 * Sin, hy = width / 2 * Sin + Thickness / 2 * Cos;
        blocks.Add(new Block { type = BlockType.Ramp, center = edge - new Vector3(Mathf.Sign(tilt) * hx, hy, 0), size = new Vector3(width, Thickness, length), tilt = tilt });
    }

    // 稜線を共有する 2 枚で屋根を作る（左面は -X へ、右面は +X へ下る）
    static void Roof(List<Block> blocks, Vector3 peak, float length, float width)
    {
        Ramp(blocks, peak, length, width, Tilt);
        Ramp(blocks, peak, length, width, -Tilt);
    }

    // +Tilt 面の上端（x, y）から法線 (-sin, cos) 方向に浮かせた点。区間の頭から少し入った Z に置く
    static Vector3 Hover(float x, float y, float zStart) => new Vector3(x - RespawnLift * Sin, y + RespawnLift * Cos, zStart + ZoneDepth / 2);

    // 区間の頭のチェックポイント。上は区間の上端 + ZoneHeadroom（前の区間から飛んでくる高さ）、下は区間の下端まで
    static Checkpoint Cp(float zStart, float width, float top, float bottom, Vector3 respawn) => new Checkpoint {
        center = new Vector3(0, (top + ZoneHeadroom + bottom) / 2, zStart + ZoneDepth / 2),
        size = new Vector3(width, top + ZoneHeadroom - bottom, ZoneDepth),
        respawnPos = respawn, respawnYaw = 0 };

    // 回転した箱の一番低い点
    static float Bottom(Block b)
    {
        var m = Matrix4x4.Rotate(Quaternion.Euler(0, b.yaw, b.tilt));
        return b.center.y - (Mathf.Abs(m.m10) * b.size.x + Mathf.Abs(m.m11) * b.size.y + Mathf.Abs(m.m12) * b.size.z) / 2;
    }
}
