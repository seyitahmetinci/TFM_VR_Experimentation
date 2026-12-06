using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Puzzle.Tests.PlayMode
{
    // Plays the real Puzzle scene in the LONG distance variant (Desktop) and checks that the long grabber
    // reaches the hats and places them like the short one does.
    public class PuzzleDesktopLongDistanceTests : PuzzlePlayTestBase
    {
        protected override string Variant => "V2_Larga_Distancia";

        private Component grabber;
        private Camera cam;

        [UnitySetUp]
        public IEnumerator SetUpTheLongPlayer()
        {
            grabber = PuzzleSceneProbe.ActiveComponent("DesktopLongDistanceGrabber");
            cam = PuzzleSceneProbe.Get<Camera>(grabber, "cam");

            // the first-person controller puts the camera back every frame, so it is switched off while the test aims the camera
            ((Behaviour)PuzzleSceneProbe.ActiveComponent("DesktopFirstPersonController")).enabled = false;
            yield return null;
        }

        [Test]
        public void TheLongVariantUsesTheLongReach()
        {
            Assert.GreaterOrEqual(PuzzleSceneProbe.Get<float>(grabber, "pickupRange"), 10f, "pick-up range");
            Assert.GreaterOrEqual(PuzzleSceneProbe.Get<float>(grabber, "standMaxDistance"), 10f, "stand distance");
        }

        // From where the player starts, aiming at each hat finds that hat (nothing blocks the way)
        [Test]
        public void EveryHat_CanBeFoundFromTheSpawnPoint()
        {
            foreach (var hat in hats)
            {
                Vector3 target = hat.Value.transform.position + Vector3.up * 0.05f;
                cam.transform.rotation = Quaternion.LookRotation(target - cam.transform.position);

                var found = PuzzleSceneProbe.Call(grabber, "FindHatInFront") as Component;

                Assert.IsNotNull(found, "a hat is found when aiming at " + hat.Key);
                Assert.AreEqual(hat.Key, found.gameObject.name, "the hat found when aiming at " + hat.Key);
            }
        }

        // The player's way, from a distance: pick the hat up, aim at its stand, place it. Same log order as the short variant.
        [UnityTest]
        public IEnumerator PlacingAHatFromTheHand_LogsAGARREPISTASUELTAAndACIERTOInThatOrder()
        {
            Vector3 hat = hats["Crown"].transform.position + Vector3.up * 0.05f;
            cam.transform.rotation = Quaternion.LookRotation(hat - cam.transform.position);
            PuzzleSceneProbe.Call(grabber, "TryPickup");
            yield return new WaitForSeconds(0.4f); // the hat flies to the hand

            Vector3 snap = PuzzleSceneProbe.Get<Vector3>(stands["Crown"], "SnapPosition");
            cam.transform.rotation = Quaternion.LookRotation(snap - cam.transform.position);
            PuzzleSceneProbe.Call(grabber, "TryDropOrPlace");
            yield return new WaitForSeconds(0.6f); // the hat glides onto the stand and the stand takes it

            Assert.IsTrue(StandHolds("Crown", "Crown"), "the stand took the hat from the hand");
            string log = LogOfThisRun();
            int grabbed = log.IndexOf("AGARRE - Sombrero 'Crown' agarrado");
            int clue = log.IndexOf("PISTA - Pista mostrada para sombrero 'Crown'");
            int released = log.IndexOf("SUELTA - Sombrero 'Crown' soltado");
            int scored = log.IndexOf("ACIERTO - Sombrero 'Crown' colocado correctamente en stand 'Crown'");
            Assert.GreaterOrEqual(grabbed, 0, "AGARRE is written");
            Assert.Greater(clue, grabbed, "PISTA comes after AGARRE");
            Assert.Greater(released, clue, "SUELTA comes after PISTA");
            Assert.Greater(scored, released, "ACIERTO comes after SUELTA");
        }
    }
}
