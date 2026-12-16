using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MLNFeedbacks.Tests
{
    public class FeedbackTests
    {
        GameObject _cube;
        FeedbackPlayer _player;

        [SetUp]
        public void SetUp()
        {
            FeedbackPlayer.GlobalEnabled = true;
            _cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _player = _cube.AddComponent<FeedbackPlayer>();
        }

        [TearDown]
        public void TearDown()
        {
            FeedbackPlayer.GlobalEnabled = true;
            Object.Destroy(_cube);
        }

        [UnityTest]
        public IEnumerator PunchScale_GrossitPuisRevientALaTailleDOrigine()
        {
            var punch = _player.Add<PunchScaleFeedback>();
            punch.duration = 0.2f;
            punch.curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            Assert.Greater(_cube.transform.localScale.x, 1f, "Le cube doit grossir pendant l'effet.");

            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(Vector3.one, _cube.transform.localScale, "Le cube doit revenir à sa taille d'origine.");
        }

        [UnityTest]
        public IEnumerator Shake_BougePuisRevientALaPositionDOrigine()
        {
            var start = new Vector3(1f, 2f, 3f);
            _cube.transform.localPosition = start;
            var shake = _player.Add<ShakeFeedback>();
            shake.duration = 0.2f;
            shake.strength = 0.5f;

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            Assert.AreNotEqual(start, _cube.transform.localPosition, "Le cube doit bouger pendant l'effet.");

            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(start, _cube.transform.localPosition, "Le cube doit revenir à sa position d'origine.");
        }

        [UnityTest]
        public IEnumerator ColorFlash_ChangeLaCouleurPuisRevient()
        {
            var renderer = _cube.GetComponent<Renderer>();
            string property = renderer.sharedMaterial.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";

            // Couleur d'origine telle que le MaterialPropertyBlock la stocke.
            var reference = new MaterialPropertyBlock();
            reference.SetColor(property, renderer.sharedMaterial.GetColor(property));
            Color start = reference.GetColor(property);

            var flash = _player.Add<ColorFlashFeedback>();
            flash.duration = 0.2f;
            flash.flashColor = new Color(1f, 0f, 0f, 1f);
            flash.curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);
            var block = new MaterialPropertyBlock();

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            renderer.GetPropertyBlock(block);
            Assert.AreNotEqual(start, block.GetColor(property), "La couleur doit changer pendant l'effet.");

            yield return new WaitForSeconds(0.3f);
            renderer.GetPropertyBlock(block);
            Assert.AreEqual(start, block.GetColor(property), "La couleur doit revenir à l'origine.");
        }

        [UnityTest]
        public IEnumerator FeedbackPlayer_LanceTousLesFeedbacks()
        {
            _player.Add<PunchScaleFeedback>().duration = 0.2f;
            var shake = _player.Add<ShakeFeedback>();
            shake.duration = 0.2f;
            shake.strength = 0.5f;
            shake.curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            Assert.AreNotEqual(Vector3.one, _cube.transform.localScale, "Le punch doit être lancé.");
            Assert.AreNotEqual(Vector3.zero, _cube.transform.localPosition, "Le shake doit être lancé.");
        }

        [UnityTest]
        public IEnumerator FeedbackPlayer_NeJouePasSiDesactiveGlobalement()
        {
            _player.Add<PunchScaleFeedback>().duration = 0.2f;
            FeedbackPlayer.GlobalEnabled = false;

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            Assert.AreEqual(Vector3.one, _cube.transform.localScale, "Aucun feedback ne doit jouer.");
        }

        [UnityTest]
        public IEnumerator Relancer_PendantLeDelai_NeCassePasLObjet()
        {
            var punch = _player.Add<PunchScaleFeedback>();
            punch.delay = 0.1f;
            punch.duration = 0.2f;

            _player.Play();
            yield return new WaitForSeconds(0.02f);
            _player.Play();
            yield return null;
            Assert.AreEqual(Vector3.one, _cube.transform.localScale, "Relancer pendant le délai ne doit pas modifier l'objet.");

            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(Vector3.one, _cube.transform.localScale);
        }

        [UnityTest]
        public IEnumerator Stop_RemetLObjetToutDeSuite()
        {
            var punch = _player.Add<PunchScaleFeedback>();
            punch.duration = 1f;
            punch.curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            Assert.Greater(_cube.transform.localScale.x, 1f, "Le cube doit grossir pendant l'effet.");

            _player.Stop();
            Assert.AreEqual(Vector3.one, _cube.transform.localScale, "Stop doit remettre la taille d'origine immédiatement.");
        }

        [UnityTest]
        public IEnumerator Desactiver_RemetLObjetDansSonEtat()
        {
            var punch = _player.Add<PunchScaleFeedback>();
            punch.duration = 1f;
            punch.curve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);

            _player.Play();
            yield return new WaitForSeconds(0.05f);
            Assert.Greater(_cube.transform.localScale.x, 1f, "Le cube doit grossir pendant l'effet.");

            _player.enabled = false;
            Assert.AreEqual(Vector3.one, _cube.transform.localScale, "Désactiver le Feedback Player doit remettre l'objet comme avant.");
        }
    }
}
