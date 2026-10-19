using System.Linq;
using NUnit.Framework;
using UnityEngine;

// マップが「成立している」ことの最低限の検査
public class MapSanityTests
{
    [Test] public void EveryMapHasStartGoalAndAtLeastFiveCheckpoints() {
        foreach (var m in Maps.All) {
            Assert.IsNotNull(m.start, m.name); Assert.IsNotNull(m.goal, m.name);
            Assert.GreaterOrEqual(m.checkpoints.Count, 5, m.name); } }
    [Test] public void EveryRespawnIsAboveKillY() {
        foreach (var m in Maps.All) foreach (var c in m.checkpoints)
            Assert.Greater(c.respawnPos.y, m.killY, m.name); }
    [Test] public void EveryRampIsSteeperThanGroundAngle() {
        foreach (var m in Maps.All) foreach (var b in m.blocks.Where(b => b.type == BlockType.Ramp))
            Assert.Greater(Mathf.Abs(b.tilt), 45f, m.name); }
}
