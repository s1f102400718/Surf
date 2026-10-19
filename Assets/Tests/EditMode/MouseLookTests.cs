using NUnit.Framework;
using UnityEngine;

public class MouseLookTests
{
    [Test] public void PitchClampsAt89() {
        var yaw = new GameObject("yaw").transform;
        var look = new GameObject("cam").AddComponent<MouseLook>();
        look.yawTarget = yaw; look.sensitivity = 1f;
        look.AddLook(new Vector2(0, 1000));  Assert.AreEqual(89f, look.Pitch, 1e-3f);
        look.AddLook(new Vector2(0, -5000)); Assert.AreEqual(-89f, look.Pitch, 1e-3f); }
    [Test] public void YawGoesToYawTarget() {
        var yaw = new GameObject("yaw").transform;
        var look = new GameObject("cam").AddComponent<MouseLook>();
        look.yawTarget = yaw; look.sensitivity = 1f;
        look.AddLook(new Vector2(90, 0));
        Assert.AreEqual(90f, yaw.eulerAngles.y, 1e-3f); }
}
