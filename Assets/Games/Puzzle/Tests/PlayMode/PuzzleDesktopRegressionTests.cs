using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace TFM.Puzzle.Tests.PlayMode
{
    // Plays the real Puzzle scene (Desktop, short variant) and checks what the contract promises:
    // the hats and stands behave, and the log gets the lines the experiments rely on.
    // A run writes to the real Puzzle log, so the file is copied aside before and put back after, and so is the saved mode.
    public class PuzzleDesktopRegressionTests
    {
        private const string ScenePath = "PuzzleScene";
        private const string LogFile = "Assets/Logs/3-PuzzleSceneLogs/puzzle-game4-log.txt";

        private string logPath;
        private string logBackup;
        private bool logExisted;
        private long logLengthBeforeTheRun;
        private int savedMode;
        private string savedObject;
        private bool hadSavedMode;
        private bool hadSavedObject;

        private Dictionary<string, Component> stands;
        private Dictionary<string, GameObject> hats;
        private Dictionary<string, Vector3> startPositions;
        private Component button;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            logPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, LogFile);
            logExisted = File.Exists(logPath);
            logBackup = Path.GetTempFileName();
            if (logExisted) File.Copy(logPath, logBackup, true);
            logLengthBeforeTheRun = logExisted ? new FileInfo(logPath).Length : 0;

            hadSavedMode = PlayerPrefs.HasKey("game_mode");
            savedMode = PlayerPrefs.GetInt("game_mode", 0);
            hadSavedObject = PlayerPrefs.HasKey("ObjectToActivate");
            savedObject = PlayerPrefs.GetString("ObjectToActivate", "");
            PlayerPrefs.SetInt("game_mode", 0);                              // Desktop
            PlayerPrefs.SetString("ObjectToActivate", "V1_Corta_Distancia"); // short variant

            yield return SceneManager.LoadSceneAsync(ScenePath);

            // Start() runs, the rig is installed, the hats settle, and the check button's cooldown clock (it starts at 0) has run out
            yield return new WaitForSeconds(2f);

            button = PuzzleSceneProbe.ActiveCheckButton();
            stands = PuzzleSceneProbe.StandsByHatName();
            hats = PuzzleSceneProbe.HatsByName();
            startPositions = new Dictionary<string, Vector3>();
            foreach (var hat in hats)
                startPositions[hat.Key] = hat.Value.transform.position;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            yield return null;

            if (logExisted) File.Copy(logBackup, logPath, true);
            else if (File.Exists(logPath)) File.Delete(logPath);
            File.Delete(logBackup);

            if (hadSavedMode) PlayerPrefs.SetInt("game_mode", savedMode); else PlayerPrefs.DeleteKey("game_mode");
            if (hadSavedObject) PlayerPrefs.SetString("ObjectToActivate", savedObject); else PlayerPrefs.DeleteKey("ObjectToActivate");
        }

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

            // Only the Crown's clue is on while the Crown is in the hand
            CollectionAssert.AreEqual(new[] { "Clue1" }, CluesShown(), "the clue of the hat in the hand");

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

            PuzzleSceneProbe.Call(button, "ManualPress");

            // The wrong hat waits 1.5 s on its stand so the player sees it, and then goes back to where it started
            yield return new WaitForSeconds(2.5f);

            Vector3 police = hats["PoliceCap"].transform.position;
            Vector3 start = startPositions["PoliceCap"];
            Assert.Less(Vector2.Distance(new Vector2(police.x, police.z), new Vector2(start.x, start.z)), 0.05f, "the wrong hat is back at its start");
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

        // ───────────── helpers ─────────────

        private void PlaceOn(string hatName, string standOfHat)
        {
            PuzzleSceneProbe.Call(stands[standOfHat], "ForcePlaceHat", hats[hatName]);
        }

        private bool StandHolds(string standOfHat, string hatName)
        {
            return (bool)PuzzleSceneProbe.Call(stands[standOfHat], "HoldsHat", hats[hatName]);
        }

        // The colour the highlight puts on the first material of a renderer
        private static Color BaseColorOnTheRenderer(Renderer target)
        {
            var block = new MaterialPropertyBlock();
            target.GetPropertyBlock(block, 0);
            return block.GetColor("_BaseColor");
        }

        // True when no material of the renderer carries a colour override
        private static bool HasNoHighlight(Renderer target)
        {
            var block = new MaterialPropertyBlock();
            for (int i = 0; i < target.sharedMaterials.Length; i++)
            {
                target.GetPropertyBlock(block, i);
                if (!block.isEmpty) return false;
            }

            return true;
        }

        // The names of the clue panels that are on now (the children of CluesPanels)
        private static List<string> CluesShown()
        {
            var shown = new List<string>();
            var panels = GameObject.Find("CluesPanels");
            Assert.IsNotNull(panels, "the scene has CluesPanels");

            foreach (Transform clue in panels.transform)
            {
                if (clue.gameObject.activeSelf) shown.Add(clue.name);
            }

            return shown;
        }

        // What this run added to the Puzzle log
        private string LogOfThisRun()
        {
            using (var stream = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                stream.Seek(logLengthBeforeTheRun, SeekOrigin.Begin);
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                    return reader.ReadToEnd();
            }
        }
    }
}
