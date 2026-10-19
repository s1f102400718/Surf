using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Utils;

public class SurfMathTests
{
    [Test] public void AirAccelerateFromRestGainsWishSpeed() {
        var v = SurfMath.Accelerate(Vector3.zero, Vector3.right, 30f, 150f, 0.01f);
        Assert.That(v, Is.EqualTo(new Vector3(30, 0, 0)).Using(Vector3EqualityComparer.Instance)); }
    [Test] public void AirAccelerateDoesNothingWhenAlreadyFasterThanWishSpeedInThatDirection() {
        var v = SurfMath.Accelerate(new Vector3(100, 0, 0), Vector3.right, 30f, 150f, 0.01f);
        Assert.AreEqual(new Vector3(100, 0, 0), v); }
    [Test] public void AirAccelerateSidewaysAddsSpeedRegardlessOfForwardSpeed() {   // これが strafe 加速の正体
        var v = SurfMath.Accelerate(new Vector3(1000, 0, 0), Vector3.forward, 30f, 150f, 0.01f);
        Assert.AreEqual(new Vector3(1000, 0, 30), v); }
    [Test] public void FrictionAt250DropsTo240() {
        var v = SurfMath.Friction(new Vector3(250, 0, 0), 4f, 100f, 0.01f);
        Assert.AreEqual(240f, v.x, 1e-3f); }
    [Test] public void FrictionBelowStopSpeedUsesStopSpeedAsControl() {
        var v = SurfMath.Friction(new Vector3(50, 0, 0), 4f, 100f, 0.01f);   // drop = 100*4*0.01 = 4
        Assert.AreEqual(46f, v.x, 1e-3f); }
    [Test] public void FrictionLeavesVerticalAlone() {
        var v = SurfMath.Friction(new Vector3(250, -300, 0), 4f, 100f, 0.01f);
        Assert.AreEqual(-300f, v.y); }
    [Test] public void ClipVelocityRemovesNormalComponent() {
        var v = SurfMath.ClipVelocity(new Vector3(100, -100, 0), Vector3.up, 1f);
        Assert.AreEqual(new Vector3(100, 0, 0), v); }
    [Test] public void ClipVelocityOn60DegRampKeepsHalfTheSpeed() {
        var n = new Vector3(-Mathf.Sin(60 * Mathf.Deg2Rad), Mathf.Cos(60 * Mathf.Deg2Rad), 0);
        var v = SurfMath.ClipVelocity(new Vector3(300, 0, 0), n, 1f);
        Assert.AreEqual(150f, v.magnitude, 1e-2f); }
}
