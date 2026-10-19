using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MapBuilderTests
{
    [TearDown] public void TearDown()
    {
        foreach (var g in GameObject.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.name == "Map").Select(t => t.gameObject).ToList())
            Object.DestroyImmediate(g);
    }

    static MapData TwoBlockMap() => new MapData {
        name = "t", startPos = Vector3.zero, killY = -1000,
        start = new Checkpoint { center = Vector3.zero, size = Vector3.one * 100 },
        goal = new Checkpoint { center = new Vector3(0, 0, 500), size = Vector3.one * 100 },
        checkpoints = new List<Checkpoint> { new Checkpoint { center = new Vector3(0,0,250), size = Vector3.one * 100, respawnPos = new Vector3(0, 50, 250), respawnYaw = 0 } },
        blocks = new List<Block> {
            new Block { type = BlockType.Floor, center = Vector3.zero, size = new Vector3(512, 32, 512) },
            new Block { type = BlockType.Ramp, center = new Vector3(300, 0, 0), size = new Vector3(512, 32, 1024), yaw = 90, tilt = 60 } } };

    [Test] public void BuildCreatesBlocksAndZonesUnderMapRoot() {
        var root = MapBuilder.Build(TwoBlockMap());
        Assert.AreEqual("Map", root.name);
        Assert.AreEqual(2, root.GetComponentsInChildren<MeshRenderer>().Length);
        Assert.AreEqual(3, root.GetComponentsInChildren<Zone>().Length); }

    [Test] public void RampGetsYawAndTilt() {
        var root = MapBuilder.Build(TwoBlockMap());
        var ramp = root.transform.Find("Ramp1");
        Assert.AreEqual(Quaternion.Euler(0, 90, 60).eulerAngles, ramp.rotation.eulerAngles);
        Assert.AreEqual(new Vector3(512, 32, 1024), ramp.localScale); }

    [Test] public void BuildTwiceLeavesOnlyNewBlocks() {
        MapBuilder.Build(TwoBlockMap());
        var root = MapBuilder.Build(TwoBlockMap());
        Assert.AreEqual(1, GameObject.FindObjectsByType<Transform>(FindObjectsSortMode.None).Count(t => t.name == "Map"));
        Assert.AreEqual(2, root.GetComponentsInChildren<MeshRenderer>().Length); }
}
