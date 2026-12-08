using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace TFM.Puzzle.Tests.PlayMode
{
    // Plays the real Puzzle scene (Desktop, short variant) and checks what the contract promises:
    // the hats and stands behave, and the log gets the lines the experiments rely on.
    public class PuzzleDesktopRegressionTests : PuzzlePlayTestBase
    {
        [Test]
        public void TheSceneHasFiveStandsAndSixHats()
        {
            Assert.AreEqual(5, stands.Count, "stands");
            Assert.AreEqual(6, hats.Count, "hats");
        }

        [Test]
        public void StartOfTheGame_WritesTheHeader()
        {
            string log = LogOfThisRun();

            StringAssert.Contains("=== INICIO DEL PUZZLE ===", log);
            StringAssert.Contains("Objetivo: Colocar 5 sombreros en sus stands correctos", log);
        }

        [Test]
        public void StartOfTheGame_RecordsTheVersionAndMode()
        {
            string[] lines = File.ReadAllLines(runsPath);

            StringAssert.EndsWith("| V1_Corta_Distancia | Desktop", lines[lines.Length - 1]);
        }

        [UnityTest]
        public IEnumerator RightHatOnItsStand_IsTakenAndLoggedAsACIERTO()
        {
            PlaceOn("Crown", "Crown");
            yield return null;

            Assert.IsTrue(StandHolds("Crown", "Crown"));
            string log = LogOfThisRun();
            StringAssert.Contains("ACIERTO - Sombrero 'Crown' colocado correctamente en stand 'Crown'", log);
            StringAssert.Contains("Progreso: 1/5 sombreros correctos", log);
        }

        [UnityTest]
        public IEnumerator WrongHatOnAStand_IsLoggedAsERROR()
        {
            PlaceOn("PoliceCap", "CowboyHat");
            yield return null;

            string log = LogOfThisRun();
            StringAssert.Contains("ERROR - Sombrero 'PoliceCap' colocado incorrectamente en stand 'CowboyHat'", log);
            StringAssert.DoesNotContain("ACIERTO", log);
        }

        [UnityTest]
        public IEnumerator AStandHoldsOnlyOneHat()
        {
            PlaceOn("Crown", "Crown");
            yield return null;
            Vector3 vikingBefore = hats["VikingHelmet"].transform.position;

            PlaceOn("VikingHelmet", "Crown"); // the stand is taken: refused
            yield return null;

            Assert.IsTrue(StandHolds("Crown", "Crown"), "the stand keeps the first hat");
            Assert.IsFalse(StandHolds("Crown", "VikingHelmet"), "the second hat is not taken");
            Assert.AreEqual(vikingBefore, hats["VikingHelmet"].transform.position, "the refused hat stays where it was");
        }

        // The player's way: pick the hat up with the grabber, aim at the stand, place it. The order of these lines is
        // what the experiments rely on: the hat is let go (SUELTA) before the placement is scored (ACIERTO).
        [UnityTest]
        public IEnumerator PlacingAHatFromTheHand_LogsAGARREPISTASUELTAAndACIERTOInThatOrder()
        {
            var grabber = PuzzleSceneProbe.ActiveComponent("DesktopGrabber");
            var cam = PuzzleSceneProbe.Get<Camera>(grabber, "cam");

            // Look at the Crown from 30 cm and pick it up
            Vector3 hat = hats["Crown"].transform.position + Vector3.up * 0.05f;
            Vector3 beside = new Vector3(0.3f, 0.1f, 0f);
            cam.transform.SetPositionAndRotation(hat + beside, Quaternion.LookRotation(-beside));
            PuzzleSceneProbe.Call(grabber, "TryPickup");
            yield return new WaitForSeconds(0.4f); // the hat flies to the hand

            // Only the Crown's clue is on while the Crown is in the hand, and the hat has flown to the hold point
            CollectionAssert.AreEqual(new[] { "Clue1" }, CluesShown(), "the clue of the hat in the hand");
            var holdPoint = PuzzleSceneProbe.Get<Transform>(grabber, "holdPoint");
            Assert.Less(Vector3.Distance(hats["Crown"].transform.position, holdPoint.position), 0.02f, "the hat is at the hold point");

            // Look at the Crown's stand from 50 cm and place the hat
            Vector3 snap = PuzzleSceneProbe.Get<Vector3>(stands["Crown"], "SnapPosition");
            Vector3 before = new Vector3(0f, 0.15f, -0.5f);
            cam.transform.SetPositionAndRotation(snap + before, Quaternion.LookRotation(-before));
            PuzzleSceneProbe.Call(grabber, "TryDropOrPlace");
            yield return new WaitForSeconds(0.6f); // the hat glides onto the stand and the stand takes it

            Assert.IsTrue(StandHolds("Crown", "Crown"), "the stand took the hat from the hand");
            CollectionAssert.IsEmpty(CluesShown(), "no clue once the hat is let go");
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

        // The hat in the hand is hidden while a free stand is aimed at (the stand shows its ghost instead), and visible again when looking away
        [UnityTest]
        public IEnumerator HatInTheHand_IsHiddenWhileAimingAtAFreeStandAndVisibleAgainWhenLookingAway()
        {
            var grabber = PuzzleSceneProbe.ActiveComponent("DesktopGrabber");
            var cam = PuzzleSceneProbe.Get<Camera>(grabber, "cam");
            ((Behaviour)PuzzleSceneProbe.ActiveComponent("DesktopFirstPersonController")).enabled = false;
            var crownRenderer = hats["Crown"].GetComponentInChildren<Renderer>();

            Vector3 hat = hats["Crown"].transform.position + Vector3.up * 0.05f;
            Vector3 beside = new Vector3(0.3f, 0.1f, 0f);
            cam.transform.SetPositionAndRotation(hat + beside, Quaternion.LookRotation(-beside));
            PuzzleSceneProbe.Call(grabber, "TryPickup");
            yield return new WaitForSeconds(0.4f); // the hat flies to the hand
            Assert.IsTrue(crownRenderer.enabled, "the hat in the hand is visible while no stand is aimed at");

            Vector3 snap = PuzzleSceneProbe.Get<Vector3>(stands["Crown"], "SnapPosition");
            Vector3 before = new Vector3(0f, 0.15f, -0.5f);
            cam.transform.SetPositionAndRotation(snap + before, Quaternion.LookRotation(-before));
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(crownRenderer.enabled, "the hat in the hand is hidden while the stand shows its ghost");

            cam.transform.rotation = Quaternion.LookRotation(Vector3.up);
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(crownRenderer.enabled, "the hat is visible again when looking away from the stand");
        }

        // The hat that can be picked up lights up; it goes back to normal when the player looks away or takes it
        [UnityTest]
        public IEnumerator AimingAtAHat_BrightensItAndLookingAwayOrPickingItUpRestoresIt()
        {
            var grabber = PuzzleSceneProbe.ActiveComponent("DesktopGrabber");
            var cam = PuzzleSceneProbe.Get<Camera>(grabber, "cam");
            var crown = hats["Crown"].GetComponentInChildren<Renderer>();

            // the first-person controller puts the camera back every frame, so it is switched off while the test aims the camera
            ((Behaviour)PuzzleSceneProbe.ActiveComponent("DesktopFirstPersonController")).enabled = false;

            Color original = crown.sharedMaterials[0].GetColor("_BaseColor");

            Vector3 hat = hats["Crown"].transform.position + Vector3.up * 0.05f;
            Vector3 beside = new Vector3(0.3f, 0.1f, 0f);
            cam.transform.SetPositionAndRotation(hat + beside, Quaternion.LookRotation(-beside));
            yield return new WaitForSeconds(0.4f);

            Color lit = BaseColorOnTheRenderer(crown);
            Assert.Greater(lit.r + lit.g + lit.b, original.r + original.g + original.b, "the aimed-at hat is brighter");

            cam.transform.rotation = Quaternion.LookRotation(Vector3.up);
            yield return new WaitForSeconds(0.2f);
            Assert.IsTrue(HasNoHighlight(crown), "looking away restores the hat");

            cam.transform.SetPositionAndRotation(hat + beside, Quaternion.LookRotation(-beside));
            yield return new WaitForSeconds(0.3f);
            PuzzleSceneProbe.Call(grabber, "TryPickup");
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(HasNoHighlight(crown), "a hat in the hand is not highlighted");
        }

        // VR: a hand hovering over the hat lights it up; once the hand grabs it, the light goes (the hat is held).
        // The hover and the grab are asked of the XR interaction manager directly, which is the state a real hand or ray produces.
        [UnityTest]
        public IEnumerator VRHand_HoveringAHat_LightsItUpUntilItIsGrabbed()
        {
            var crown = hats["Crown"];
            var crownRenderer = crown.GetComponentInChildren<Renderer>();
            Assert.IsNotNull(crown.GetComponent("VRHatHoverHighlight"), "the hat has the VR highlight");
            Color original = crownRenderer.sharedMaterials[0].GetColor("_BaseColor");

            var grab = crown.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            var hand = new GameObject("Test Hand");
            var interactor = hand.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();
            interactor.interactionManager = grab.interactionManager; // the same manager as the hats, not one of its own

            var hover = (UnityEngine.XR.Interaction.Toolkit.Interactors.IXRHoverInteractor)interactor;
            var select = (UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor)interactor;
            var hovered = (UnityEngine.XR.Interaction.Toolkit.Interactables.IXRHoverInteractable)grab;
            var selected = (UnityEngine.XR.Interaction.Toolkit.Interactables.IXRSelectInteractable)grab;

            grab.interactionManager.HoverEnter(hover, hovered);
            yield return new WaitForSeconds(0.4f);
            Color lit = BaseColorOnTheRenderer(crownRenderer);
            Assert.Greater(lit.r + lit.g + lit.b, original.r + original.g + original.b, "the hovered hat is brighter");

            grab.interactionManager.SelectEnter(select, selected);
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(HasNoHighlight(crownRenderer), "a grabbed hat is not highlighted");

            grab.interactionManager.SelectExit(select, selected);
            grab.interactionManager.HoverExit(hover, hovered);
            Object.Destroy(hand);
        }

        [UnityTest]
        public IEnumerator Check_WithARightAndAWrongHat_SendsTheWrongOneBackAndKeepsTheRightOne()
        {
            PlaceOn("Crown", "Crown");
            PlaceOn("PoliceCap", "CowboyHat");
            yield return new WaitForSeconds(0.3f); // the placed hats settle
            Physics.SyncTransforms();

            Vector3 onTheStand = hats["PoliceCap"].transform.position;
            Vector3 start = startPositions["PoliceCap"];
            PuzzleSceneProbe.Call(button, "ManualPress");

            // The wrong hat waits 1.5 s on its stand so the player sees it, and then glides back (0.6 s) to where it started
            yield return new WaitForSeconds(1.8f);

            Vector3 halfway = hats["PoliceCap"].transform.position;
            Assert.Greater(Vector3.Distance(halfway, onTheStand), 0.05f, "half way, the hat has left the stand");
            Assert.Greater(Vector2.Distance(new Vector2(halfway.x, halfway.z), new Vector2(start.x, start.z)), 0.05f, "half way, the hat has not arrived yet");
            Assert.IsFalse(hats["PoliceCap"].GetComponentInChildren<Collider>().enabled, "a gliding hat cannot be grabbed or bump the others");

            yield return new WaitForSeconds(1.0f);

            Vector3 police = hats["PoliceCap"].transform.position;
            Assert.Less(Vector2.Distance(new Vector2(police.x, police.z), new Vector2(start.x, start.z)), 0.05f, "the wrong hat is back at its start");
            Assert.IsTrue(hats["PoliceCap"].GetComponentInChildren<Collider>().enabled, "the hat can be grabbed again once it is back");
            Assert.IsFalse(hats["PoliceCap"].GetComponent<Rigidbody>().isKinematic, "the hat is under physics again");
            Assert.IsTrue(StandHolds("Crown", "Crown"), "the right hat stays on its stand");
            StringAssert.DoesNotContain("PUZZLE COMPLETADO", LogOfThisRun());
        }

        [UnityTest]
        public IEnumerator Check_WithAllHatsRight_WritesTheCompletion()
        {
            foreach (var hatName in new[] { "MagicianHat", "Crown", "CowboyHat", "VikingHelmet", "PoliceCap" })
                PlaceOn(hatName, hatName);
            yield return new WaitForSeconds(0.4f); // the placed hats settle
            Physics.SyncTransforms();

            PuzzleSceneProbe.Call(button, "ManualPress");

            // Read the log right away: two seconds later the scene changes to the Game Over scene
            string log = LogOfThisRun();
            StringAssert.Contains("=== PUZZLE COMPLETADO ===", log);
            StringAssert.Contains("- Aciertos: 5", log);
            StringAssert.Contains("- Errores: 0", log);
        }
    }
}
