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
    // What every play test of the Puzzle scene shares: it loads the real scene (Desktop, the variant given by Variant)
    // and gives the tests the stands, hats and check button, plus a few helpers.
    // A run writes to the real Puzzle log, so the file is copied aside before and put back after, and so is the saved mode.
    public abstract class PuzzlePlayTestBase
    {
        private const string ScenePath = "PuzzleScene";
        private const string LogFile = "Assets/Logs/3-PuzzleSceneLogs/puzzle-game4-log.txt";

        protected string logPath;
        private string logBackup;
        private bool logExisted;
        private long logLengthBeforeTheRun;
        private int savedMode;
        private string savedObject;
        private bool hadSavedMode;
        private bool hadSavedObject;

        protected Dictionary<string, Component> stands;
        protected Dictionary<string, GameObject> hats;
        protected Dictionary<string, Vector3> startPositions;
        protected Component button;

        // The variant of the game to play: the short one by default
        protected virtual string Variant => "V1_Corta_Distancia";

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
            PlayerPrefs.SetInt("game_mode", 0); // Desktop
            PlayerPrefs.SetString("ObjectToActivate", Variant);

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

        // ───────────── helpers ─────────────

        protected void PlaceOn(string hatName, string standOfHat)
        {
            PuzzleSceneProbe.Call(stands[standOfHat], "ForcePlaceHat", hats[hatName]);
        }

        protected bool StandHolds(string standOfHat, string hatName)
        {
            return (bool)PuzzleSceneProbe.Call(stands[standOfHat], "HoldsHat", hats[hatName]);
        }

        // The colour the highlight puts on the first material of a renderer
        protected static Color BaseColorOnTheRenderer(Renderer target)
        {
            var block = new MaterialPropertyBlock();
            target.GetPropertyBlock(block, 0);
            return block.GetColor("_BaseColor");
        }

        // True when no material of the renderer carries a colour override
        protected static bool HasNoHighlight(Renderer target)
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
        protected static List<string> CluesShown()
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
        protected string LogOfThisRun()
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
