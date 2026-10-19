using System.Collections.Generic;
using UnityEngine;

// 収録マップ。1/2 キーの番号は配列の添字
public static class Maps
{
    public static MapData[] All = { TestMap() };

    // 床＋ランプ 1 枚＋チェックポイント＋ゴール。startPos は床の上（足元が床から 1 浮く）で Start ゾーンの中
    public static MapData TestMap() => new MapData {
        name = "test", startPos = new Vector3(0, 16 + 36 + 1, -300), startYaw = 0, killY = -500,
        start = new Checkpoint { center = new Vector3(0, 60, -300), size = new Vector3(200, 120, 200) },
        goal = new Checkpoint { center = new Vector3(0, 60, 450), size = new Vector3(200, 120, 200) },
        checkpoints = new List<Checkpoint> {
            new Checkpoint { center = new Vector3(0, 60, 250), size = new Vector3(200, 120, 200), respawnPos = new Vector3(0, 60, 250), respawnYaw = 0 } },
        blocks = new List<Block> {
            new Block { type = BlockType.Floor, center = Vector3.zero, size = new Vector3(1024, 32, 1024) },
            new Block { type = BlockType.Ramp, center = new Vector3(400, 0, 0), size = new Vector3(512, 32, 1024), yaw = 90, tilt = 60 } } };
}
