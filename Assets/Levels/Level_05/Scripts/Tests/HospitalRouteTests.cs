using System;
using System.Collections;
using System.Reflection;
using System.IO;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Levels.Level5.Tests
{
    public class HospitalRouteTests
    {
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        [UnityTest]
        public IEnumerator ReceptionAndWardProgression()
        {
            if (!Application.CanStreamedLevelBeLoaded("Level05_Reception") ||
                !Application.CanStreamedLevelBeLoaded("Level05_Ward"))
            {
                Assert.Ignore("Enable Reception and Ward in Scenes In Build to run the hospital integration test.");
            }
            yield return SceneManager.LoadSceneAsync("Level05_Reception");
            yield return new WaitForSeconds(0.2f);
            var animator = GameObject.FindWithTag("Player").GetComponent<Animator>();
            Assert.That(animator.GetBool("isGrounded"), Is.True, "Reception spawn should settle onto solid ground.");
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), Is.True);

            var movement = Script("Mira", "PlayerControl");

            yield return new WaitForSeconds(0.15f);
            Assert.That(animator.GetBool("isGrounded"), Is.True);
            yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), "Mira did not settle into Idle.");
            movement.enabled = false;
            animator.SetFloat("speed", 4);
            yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), "Grounded speed did not enter Walk.");
            animator.SetFloat("speed", 0);
            yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), "Stopping did not return Mira to Idle.");
            animator.SetBool("isGrounded", false);
            animator.SetFloat("yVelocity", 7);
            yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Jump"), "Ascending did not enter Jump.");
            animator.SetFloat("yVelocity", -3);
            yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Fall"), "Descending did not enter Fall.");
            movement.enabled = true;
            yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), "Landing did not return Mira to Idle.");

            var hud = Script("Main Canvas (GamePlayHUD)", "GameplayHudPanels");
            var health = Script("Mira", "MiraHealth");
            CheckHud(hud, health, 3);
            Call(health, "TakeDamage", 1);
            CheckHud(hud, health, 2);
            var pause = Script("Main Canvas (GamePlayHUD)", "GameplayHudPause");
            Call(pause, "TogglePause");
            Assert.That(Time.timeScale, Is.Zero);
            Call(pause, "Resume");
            Assert.That(Time.timeScale, Is.EqualTo(1));

            var leftLight = Script("Ceiling Light 1", "ReceptionLightFlicker");
            var recordsLight = Script("Ceiling Light 2", "ReceptionLightFlicker");
            var leftSprite = Field<SpriteRenderer>(leftLight, "fixture");
            var recordsSprite = Field<SpriteRenderer>(recordsLight, "fixture");
            var leftOff = Field<Sprite>(leftLight, "offSprite");
            var recordsOff = Field<Sprite>(recordsLight, "offSprite");
            yield return WaitFor(() => leftSprite.sprite == leftOff, "Reception fixture never flickered off.");
            Assert.That(recordsSprite.sprite, Is.SameAs(recordsOff));
            yield return WaitFor(() => leftSprite.sprite != leftOff, "Reception fixture did not relight.");
            Assert.That(recordsSprite.sprite, Is.SameAs(recordsOff), "Records fixture must wait for restored power.");
            var reception = Script("Reception Manager", "ReceptionManager");
            var wardDoor = Script("Ward door zone", "ReceptionInteractable");
            var renderer = Field<SpriteRenderer>(wardDoor, "doorRenderer");
            var openedSprite = Field<Sprite>(wardDoor, "openDoorSprite");
            var feedback = Field<TMP_Text>(reception, "messageText");
            var register = Field<GameObject>(reception, "registerPopup");
            var breaker = Field<GameObject>(reception, "breakerPopup");
            var records = Field<GameObject>(reception, "recordsPopup");
            var key = Field<GameObject>(reception, "keyIndicator");
            var input = Field<TMP_InputField>(reception, "breakerInput");

            Call(reception, "UseWardDoor", renderer, openedSprite);
            StringAssert.Contains("locked", feedback.text);
            Call(reception, "ReadRecords", "207");
            StringAssert.Contains("no power", feedback.text);
            Assert.That(records.activeSelf, Is.False);

            var receptionRouter = Script("Hospital Interactions", "HospitalInteractions");
            var receptionBody = movement.GetComponent<Rigidbody2D>();
            var registerTrigger = GameObject.Find("Register zone").GetComponent<BoxCollider2D>();
            var breakerTrigger = GameObject.Find("Breaker zone").GetComponent<BoxCollider2D>();
            var oldBreakerPosition = breakerTrigger.transform.position;
            breakerTrigger.transform.position += registerTrigger.bounds.center - breakerTrigger.bounds.center + Vector3.right * 0.2f;
            Physics2D.SyncTransforms();
            yield return PromptAt(receptionRouter, receptionBody, registerTrigger.bounds.center.x,
                receptionBody.position.y, "[E] Read register");
            Call(hud, "ToggleHelp");
            yield return null;
            Assert.That(Field<RectTransform>(receptionRouter, "banner").gameObject.activeSelf, Is.False);
            Call(receptionRouter, "ProcessInput", true);
            Assert.That(register.activeSelf, Is.False, "HUD help must block world input.");
            Call(hud, "ClosePanels");
            yield return null;
            yield return null;
            Call(receptionRouter, "ProcessInput", true);
            Assert.That(register.activeSelf, Is.True);
            yield return null;
            Assert.That(hud.enabled, Is.False, "A parchment popup owns Escape while open.");
            Assert.That(breaker.activeSelf, Is.False, "An overlapping trigger received the same E press.");
            Click(register, "Close Button");
            Call(receptionRouter, "ProcessInput", true);
            Assert.That(register.activeSelf, Is.False, "A modal closed and reopened in the same frame.");
            breakerTrigger.transform.position = oldBreakerPosition;

            Call(reception, "OpenBreaker");
            input.text = "BAD";
            Click(breaker, "Submit Button");
            Assert.That(breaker.activeSelf, Is.True);
            Assert.That(Field<TMP_Text>(reception, "breakerFeedback").text, Is.EqualTo("Incorrect maintenance code."));
            input.text = "tSc";
            Click(breaker, "Submit Button");
            Assert.That(breaker.activeSelf, Is.False);
            Assert.That(Field<GameObject>(reception, "recordsGlow").activeSelf, Is.True);
            yield return WaitFor(() => recordsSprite.sprite == Field<Sprite>(recordsLight, "litSprite"), "Records fixture did not gain power.");
            var lightGlow = Field<SpriteRenderer>(recordsLight, "glow");
            Assert.That(lightGlow.enabled, Is.True);
            yield return WaitFor(() => recordsSprite.sprite == recordsOff, "Records fixture never flickered after power was restored.");
            Assert.That(lightGlow.enabled, Is.False, "The glow must dim with its fixture.");

            Call(reception, "ReadRecords", "207");
            Assert.That(records.activeSelf, Is.True);
            Assert.That(key.activeSelf, Is.False);
            Click(records, "Close Button");
            Assert.That(key.activeSelf, Is.True);
            Assert.That(feedback.text, Is.EqualTo("Ward Key collected."));
            Canvas.ForceUpdateCanvases();
            var keyCorners = new Vector3[4];
            var heartCorners = new Vector3[4];
            key.GetComponent<RectTransform>().GetWorldCorners(keyCorners);
            FindHearts(hud).GetComponent<RectTransform>().GetWorldCorners(heartCorners);
            Assert.That(keyCorners[2].y, Is.LessThan(heartCorners[0].y), "The Ward Key must stay below the shared hearts.");
            yield return CaptureGameView("Reception-shared-HUD");
            Call(reception, "ReadRecords", "207");
            feedback.text = string.Empty;
            Click(records, "Close Button");
            Assert.That(feedback.text, Is.Empty, "The key pickup message should appear only once.");

            Call(reception, "UseWardDoor", renderer, openedSprite);
            Assert.That(renderer.sprite, Is.SameAs(openedSprite));
            yield return WaitFor(() => SceneManager.GetActiveScene().name == "Level05_Ward", "Ward did not load.");

            var wardHud = Script("Main Canvas (GamePlayHUD)", "GameplayHudPanels");
            CheckHud(wardHud, Script("Mira", "MiraHealth"), 3);
            var map = Script("Ward map zone", "WardMapInteraction");
            var router = Script("Hospital Interactions", "HospitalInteractions");
            var mapInput = Field<TMP_InputField>(map, "roomNumberInput");
            var lookup = Field<GameObject>(map, "wardMapCodePopup");
            var highlightedMap = Field<GameObject>(map, "wardMapPopup");

            var player = GameObject.FindWithTag("Player");
            Script("Mira", "PlayerControl").enabled = false;
            var body = player.GetComponent<Rigidbody2D>();
            var start = body.position;
            Assert.That(start.x, Is.EqualTo(3.78f).Within(0.03f));
            yield return PromptAt(router, body, 5.28f, start.y, "[E] Check map");
            Call(router, "ProcessInput", true);
            yield return null;
            Assert.That(lookup.activeSelf, Is.True);
            Assert.That(Field<RectTransform>(router, "banner").gameObject.activeSelf, Is.False);
            mapInput.text = "999";
            Click(lookup, "Search Button");
            StringAssert.Contains("Room not found", Field<TMP_Text>(map, "lookupFeedback").text);
            Assert.That(lookup.activeSelf, Is.True);
            Assert.That(highlightedMap.activeSelf, Is.False);
            mapInput.text = "207";
            Click(lookup, "Search Button");
            Assert.That(highlightedMap.activeSelf, Is.True);
            Click(highlightedMap, "X Button");
            Call(router, "ProcessInput", true);
            Assert.That(lookup.activeSelf, Is.False, "Closing the map must not reopen it in the same frame.");

            var ending = Script("Ward Ending", "WardEnding");
            var reveal = Field<GameObject>(ending, "revealPanel");
            var status = Field<TMP_Text>(ending, "statusText");
            var patient = Script("Escape Trigger", "PatientRunTrigger");
            var door = Script("Room 207 door zone", "Room207Door");
            Call(door, "TryEnter");
            StringAssert.Contains("music box", status.text);

            var music = Script("Music box zone", "MusicBoxInteraction");
            var mist = Field<GameObject>(music, "wardMist");
            var blocker = mist.transform.Find("Mist blocker").GetComponent<BoxCollider2D>();
            Assert.That(blocker.isTrigger, Is.False);
            var wardMovement = Script("Mira", "PlayerControl");
            var slowState = wardMovement.GetType().GetProperty("IsMovementSlowed");
            Func<bool> slowed = () => (bool)slowState.GetValue(wardMovement);
            var wardHealth = Script("Mira", "MiraHealth");
            MoveTo(body, 16.5f, start.y);
            yield return WaitFor(slowed, "Entering the visible mist should slow Mira.");
            Call(wardMovement, "ApplyMovement", 1f, false);
            Assert.That(body.velocity.x, Is.EqualTo(2.8f).Within(0.01f));
            yield return new WaitForSeconds(0.65f);
            Assert.That(body.position.x, Is.LessThan(blocker.bounds.center.x), "Mira crossed the solid mist barrier.");
            CheckHud(wardHud, wardHealth, 3);

            Call(wardMovement, "SetMovementSlow", blocker, true);
            MoveTo(body, 14.2f, start.y);
            yield return new WaitForFixedUpdate();
            yield return null;
            Assert.That(slowed(), Is.True, "Leaving the mist must preserve another active slow source.");
            Call(wardMovement, "SetMovementSlow", blocker, false);
            yield return WaitFor(() => !slowed(), "Leaving the mist should remove its slowdown.");
            Call(wardMovement, "ApplyMovement", 1f, false);
            Assert.That(body.velocity.x, Is.EqualTo(4f).Within(0.01f));

            yield return PromptAt(router, body, 15.82f, start.y, "[E] Play music box");
            yield return WaitFor(slowed, "Mira should be inside the mist at the music-box approach.");
            Call(wardMovement, "ApplyMovement", 1f, false);
            Assert.That(body.velocity.x, Is.EqualTo(2.8f).Within(0.01f));
            Call(router, "ProcessInput", true);
            Assert.That(mist.activeSelf, Is.False);
            Assert.That(status.text, Is.EqualTo("Mist cleared."));
            Assert.That(slowed(), Is.False);
            Assert.That(body.velocity.x, Is.EqualTo(4f).Within(0.01f), "Clearing the mist should restore speed immediately.");
            MoveTo(body, 17.5f, start.y);
            body.velocity = Vector2.right * 5f;
            yield return new WaitForSeconds(0.65f);
            Assert.That(body.position.x, Is.GreaterThan(18.55f), "Mira could not cross the cleared mist.");

            var bracelets = GameObject.Find("Bracelets");
            yield return PromptAt(router, body, 22.75f, start.y, "[E] Pick up bracelets");
            yield return new WaitForSeconds(0.38f);
            yield return CaptureGameView("Bracelets");
            Call(router, "ProcessInput", true);
            Assert.That(bracelets.activeSelf, Is.True, "Full health should leave the optional pickup available.");
            StringAssert.Contains("already full", status.text);
            Call(wardHealth, "TakeDamage", 1);
            CheckHud(wardHud, wardHealth, 2);
            yield return null;
            Call(router, "ProcessInput", true);
            Assert.That(bracelets.activeSelf, Is.False);
            CheckHud(wardHud, wardHealth, 3);

            MoveTo(body, 25.9f, start.y);
            body.velocity = Vector2.right * 4f;
            yield return new WaitForSeconds(0.6f);
            Assert.That(body.position.x, Is.LessThan(27.62f), "The wheelchair should block a walking Mira.");
            body.velocity = new Vector2(4f, 7f);
            float landingTime = Time.time + 0.75f;
            while (Time.time < landingTime)
            {
                yield return new WaitForFixedUpdate();
                body.velocity = new Vector2(4f, body.velocity.y);
            }
            Assert.That(body.position.x, Is.GreaterThan(28.1f), "Mira did not clear the wheelchair with a jump.");

            yield return PromptAt(router, body, 32.65f, start.y, "[E] Enter Room 207");
            yield return new WaitForSeconds(0.38f);
            yield return CaptureGameView("Enter-Room207");
            Call(router, "ProcessInput", true);
            yield return new WaitForFixedUpdate();
            Assert.That(body.position.x, Is.EqualTo(40.35f).Within(0.05f));
            Assert.That(reveal.activeSelf, Is.False);
            Assert.That(GameObject.Find("Patient wristband (251143)"), Is.Not.Null);
            Assert.That(GameObject.Find("Accident report clipboard"), Is.Not.Null);
            Assert.That(Field<GameObject>(ending, "seatedPatient").activeSelf, Is.True);
            Assert.That(Field<GameObject>(patient, "patient").activeSelf, Is.False);
            Call(ending, "LeaveRoom");
            StringAssert.Contains("Examine the evidence", status.text);
            var seated = Field<GameObject>(ending, "seatedPatient");
            var runningPatient = Field<GameObject>(patient, "patient");
            Assert.That(seated.GetComponent<CapsuleCollider2D>().isTrigger, Is.True);
            Assert.That(runningPatient.GetComponent<CapsuleCollider2D>().isTrigger, Is.True);
            MoveTo(body, seated.transform.position.x, start.y);
            yield return new WaitForFixedUpdate();
            yield return null;
            Assert.That(runningPatient.activeSelf, Is.False, "Contact with the Patient must not start the escape.");

            yield return PromptAt(router, body, 42.23f, start.y, "[E] Examine evidence");
            yield return new WaitForSeconds(0.38f);
            yield return CaptureGameView("Examine-evidence");
            Call(router, "ProcessInput", true);
            Assert.That(reveal.activeSelf, Is.True);
            yield return null;
            Assert.That(Field<RectTransform>(router, "banner").gameObject.activeSelf, Is.False);
            yield return CaptureGameView("Room207-evidence");
            Assert.That(body.velocity.x, Is.Zero);
            Click(reveal, "Close Button");
            Call(router, "ProcessInput", true);
            Assert.That(reveal.activeSelf, Is.False);
            Assert.That((bool)player.GetComponent("PlayerControl").GetType().GetProperty("InputLocked").GetValue(player.GetComponent("PlayerControl")), Is.False);
            Assert.That(runningPatient.activeSelf, Is.True);
            Assert.That(seated.activeSelf, Is.True, "The seated sprite should blend out at the escape cue.");
            var runner = runningPatient.GetComponent<Animator>();
            float runningHeight = runningPatient.transform.position.y;
            yield return WaitFor(() => runner.GetBool("RunAway"), "The blend did not cue RunAway.");
            Assert.That(runningPatient.transform.position.y, Is.EqualTo(runningHeight).Within(0.01f));
            yield return WaitFor(() => runningPatient.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("PatientRunning"),
                "The Patient did not enter the running Animator state.");
            Assert.That(wardHud.enabled, Is.True, "The shared HUD must regain keyboard input after inspection closes.");
            yield return CaptureGameView("Patient-escape");
            Assert.That((bool)ending.GetType().GetProperty("EvidenceRecorded").GetValue(ending), Is.True);
            Assert.That(Field<GameObject>(ending, "seatedPatient").activeSelf, Is.False);
            Call(ending, "OpenReveal");
            Assert.That(reveal.activeSelf, Is.False, "Evidence can only be recorded once.");
            yield return WaitFor(() => (bool)patient.GetType().GetProperty("HasReachedDoor").GetValue(patient),
                "The Patient did not flee after Mira closed the evidence comparison.");

            yield return PromptAt(router, body, 51.35f, start.y, "[E] Leave Room 207");
            yield return new WaitForSeconds(0.38f);
            yield return CaptureGameView("Leave-Room207");
            Call(router, "ProcessInput", true);
            yield return null;
            Assert.That(body.position.x, Is.EqualTo(34.28f).Within(0.05f));
            Assert.That(Field<RectTransform>(router, "banner").gameObject.activeSelf, Is.False);
            var cameraFollow = Field<MonoBehaviour>(ending, "cameraFollow");
            Assert.That(Field<float>(cameraFollow, "corridorWidth"), Is.EqualTo(37f));
            Assert.That((bool)ending.GetType().GetProperty("RoomEntered").GetValue(ending), Is.False);

            yield return PromptAt(router, body, 32.65f, start.y, "[E] Enter Room 207");
            Call(router, "ProcessInput", true);
            yield return null;
            Assert.That(Field<GameObject>(ending, "seatedPatient").activeSelf, Is.False);
            Assert.That(bracelets.activeSelf, Is.False, "A room transition must not respawn the consumed bracelets.");
            MoveTo(body, 42.23f, start.y);
            yield return new WaitForFixedUpdate();
            yield return null;
            Assert.That(Field<RectTransform>(router, "banner").gameObject.activeSelf, Is.False);
            yield return PromptAt(router, body, 51.35f, start.y, "[E] Leave Room 207");
            Call(router, "ProcessInput", true);

            yield return PromptAt(router, body, 35.68f, start.y, "[E] Leave Level 5");
            string nextScene = Field<string>(ending, "level6SceneName");
            if (Application.CanStreamedLevelBeLoaded(nextScene))
            {
                Call(router, "ProcessInput", true);
                yield return WaitFor(() => SceneManager.GetActiveScene().name == nextScene, "The Level 6 scene did not load.");
            }
            else
            {
                const string warning = "Level 5 exit: assign Level 6 Scene Name on Ward Ending (WardEnding) and enable the destination in Scenes In Build.";
                int warnings = 0;
                Application.LogCallback counter = (message, trace, type) =>
                {
                    if (type == LogType.Warning && message == warning) warnings++;
                };
                Application.logMessageReceived += counter;
                try
                {
                    LogAssert.Expect(LogType.Warning, warning);
                    Call(router, "ProcessInput", true);
                    yield return null;
                    Call(router, "ProcessInput", true);
                    Assert.That(warnings, Is.EqualTo(1));
                    StringAssert.Contains("unavailable", status.text);
                    Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Level05_Ward"));
                }
                finally
                {
                    Application.logMessageReceived -= counter;
                }
            }
            yield return SceneManager.LoadSceneAsync("Level05_Ward");
            yield return null;
            var freshPlayer = Script("Mira", "PlayerControl");
            Assert.That((bool)freshPlayer.GetType().GetProperty("IsMovementSlowed").GetValue(freshPlayer), Is.False);
            Assert.That(GameObject.Find("Bracelets"), Is.Not.Null, "Reloading the Ward starts a fresh pickup state.");
            Call(Script("Music box zone", "MusicBoxInteraction"), "PlayMusicBox");
            Call(Script("Room 207 door zone", "Room207Door"), "TryEnter");
            var freshEnding = Script("Ward Ending", "WardEnding");
            Assert.That((bool)freshEnding.GetType().GetProperty("RoomEntered").GetValue(freshEnding), Is.True,
                "Room 207 entry must work with the optional bracelets still available.");
        }

        private static void CheckHud(MonoBehaviour hud, MonoBehaviour health, int expected)
        {
            Assert.That(UnityEngine.Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>().Length, Is.EqualTo(1));
            int hudCount = 0;
            foreach (var behaviour in UnityEngine.Object.FindObjectsOfType<MonoBehaviour>())
                if (behaviour.GetType() == hud.GetType()) hudCount++;
            Assert.That(hudCount, Is.EqualTo(1));
            Assert.That((int)health.GetType().GetProperty("Hearts").GetValue(health), Is.EqualTo(expected));
            var renderer = FindHearts(hud);
            Assert.That(renderer.uvRect.y, Is.EqualTo((expected * 256f + 39f) / 1024f).Within(0.001f));
        }

        private static RawImage FindHearts(MonoBehaviour hud)
        {
            foreach (var item in hud.GetComponentsInChildren<MonoBehaviour>())
            {
                if (item.GetType().Name == "MiraHearts") return item.GetComponent<RawImage>();
            }
            throw new AssertionException("The shared HUD is missing its Mira Hearts display.");
        }

        private static IEnumerator PromptAt(MonoBehaviour router, Rigidbody2D body, float x, float y, string caption)
        {
            MoveTo(body, x, y);
            var banner = Field<RectTransform>(router, "banner");
            var label = Field<TextMeshProUGUI>(router, "label");
            yield return WaitFor(() => banner.gameObject.activeSelf && label.text == caption, "Missing prompt " + caption);
            label.ForceMeshUpdate();
            Assert.That(label.textInfo.lineCount, Is.EqualTo(1));
            Assert.That(label.GetPreferredValues(caption).x, Is.LessThan(label.rectTransform.rect.width));
            var corners = new Vector3[4];
            banner.GetWorldCorners(corners);
            var lower = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
            var upper = RectTransformUtility.WorldToScreenPoint(null, corners[2]);
            Assert.That(lower.x, Is.GreaterThanOrEqualTo(0f));
            Assert.That(lower.y, Is.GreaterThanOrEqualTo(0f));
            Assert.That(upper.x, Is.LessThanOrEqualTo(Screen.width));
            Assert.That(upper.y, Is.LessThanOrEqualTo(Screen.height));
        }

        [UnityTest]
        public IEnumerator MiraSettlesWalksAndLandsInBothScenes()
        {
            foreach (string sceneName in new[] { "Level05_Reception", "Level05_Ward" })
            {
                if (!Application.CanStreamedLevelBeLoaded(sceneName))
                    Assert.Ignore("Enable both Level 5 scenes in local Scenes In Build.");
                yield return SceneManager.LoadSceneAsync(sceneName);
                var player = GameObject.FindWithTag("Player");
                var body = player.GetComponent<Rigidbody2D>();
                var collider = player.GetComponent<BoxCollider2D>();
                var movement = Script("Mira", "PlayerControl");
                var animator = player.GetComponent<Animator>();
                var floor = GameObject.Find("Ground").GetComponent<BoxCollider2D>();

                Debug.Log($"{sceneName} spawn y={body.position.y:F3}, vy={body.velocity.y:F3}, grounded={animator.GetBool("isGrounded")}");
                Assert.That(body.bodyType, Is.EqualTo(RigidbodyType2D.Dynamic));
                Assert.That(body.gravityScale, Is.GreaterThan(0));
                Assert.That(body.simulated, Is.True);
                Assert.That(floor.isTrigger, Is.False);
                Assert.That(Physics2D.GetIgnoreLayerCollision(player.layer, floor.gameObject.layer), Is.False);
                yield return WaitFor(() => animator.GetBool("isGrounded") &&
                    animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), "Mira did not settle in Idle.");
                float idleY = body.position.y;
                Debug.Log($"{sceneName} idle y={idleY:F3}, vy={body.velocity.y:F3}, grounded=true");
                Assert.That(collider.bounds.min.y, Is.EqualTo(floor.bounds.max.y).Within(0.035f));
                if (sceneName == "Level05_Ward")
                    yield return CaptureGameView("Ward-grounded");

                movement.enabled = false;
                float startX = body.position.x;
                float cameraStart = Camera.main.transform.position.x;
                float end = Time.time + 1.8f;
                while (Time.time < end)
                {
                    Call(movement, "ApplyMovement", 1f, false);
                    yield return new WaitForFixedUpdate();
                }

                Assert.That(body.position.x, Is.GreaterThan(startX + 4f));
                Assert.That(body.position.y, Is.EqualTo(idleY).Within(0.035f));
                Assert.That(animator.GetBool("isGrounded"), Is.True);
                Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), Is.True);
                Assert.That(Camera.main.transform.position.x, Is.GreaterThan(cameraStart));
                Debug.Log($"{sceneName} walk y={body.position.y:F3}, velocity={body.velocity}, grounded=true");

                Call(movement, "ApplyMovement", 0f, false);
                Assert.That(body.velocity.x, Is.Zero);
                yield return WaitFor(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),
                    "Mira did not return to Idle after horizontal input stopped.");
                movement.enabled = true;

                body.velocity = Vector2.zero;
                var suspended = body.position + Vector2.up * 0.45f;
                body.position = suspended;
                player.transform.position = suspended;
                Physics2D.SyncTransforms();
                yield return new WaitForFixedUpdate();
                yield return null;
                Assert.That(animator.GetBool("isGrounded"), Is.False);
                Assert.That(body.velocity.y, Is.LessThan(0f));
                Debug.Log($"{sceneName} drop y={body.position.y:F3}, vy={body.velocity.y:F3}, grounded=false");
                yield return WaitFor(() => animator.GetBool("isGrounded") && Mathf.Abs(body.velocity.y) < 0.02f,
                    "Mira did not land after the drop.");
                Assert.That(body.position.y, Is.EqualTo(idleY).Within(0.035f));
                Debug.Log($"{sceneName} landed y={body.position.y:F3}, vy={body.velocity.y:F3}, grounded=true");
            }
        }

        private static IEnumerator CaptureGameView(string name)
        {
            string directory = Environment.GetEnvironmentVariable("LEVEL05_PLAYMODE_CAPTURE");
            if (string.IsNullOrEmpty(directory)) yield break;
            string output = Path.Combine(directory, name + ".png");
            ScreenCapture.CaptureScreenshot(output);
            float deadline = Time.realtimeSinceStartup + 1f;
            while (!File.Exists(output) && Time.realtimeSinceStartup < deadline) yield return null;

            var camera = Camera.main;
            var canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
            var mode = canvas.renderMode;
            int sortingOrder = canvas.sortingOrder;
            var renderCamera = canvas.worldCamera;
            float planeDistance = canvas.planeDistance;
            var sharedCanvas = GameObject.Find("Main Canvas (GamePlayHUD)")?.GetComponent<Canvas>();
            var sharedMode = sharedCanvas != null ? sharedCanvas.renderMode : RenderMode.ScreenSpaceOverlay;
            var sharedCamera = sharedCanvas != null ? sharedCanvas.worldCamera : null;
            int sharedOrder = sharedCanvas != null ? sharedCanvas.sortingOrder : 0;
            float sharedDistance = sharedCanvas != null ? sharedCanvas.planeDistance : 0f;
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;
            var target = new RenderTexture(1280, 720, 24);
            var texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
                canvas.sortingOrder = 1000;
                if (sharedCanvas != null)
                {
                    sharedCanvas.renderMode = RenderMode.ScreenSpaceCamera;
                    sharedCanvas.worldCamera = camera;
                    sharedCanvas.planeDistance = 1f;
                    sharedCanvas.sortingOrder = 999;
                }
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                texture.Apply();
                File.WriteAllBytes(Path.Combine(directory, name + "-16x9.png"), texture.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode = mode;
                canvas.sortingOrder = sortingOrder;
                canvas.worldCamera = renderCamera;
                canvas.planeDistance = planeDistance;
                if (sharedCanvas != null)
                {
                    sharedCanvas.renderMode = sharedMode;
                    sharedCanvas.worldCamera = sharedCamera;
                    sharedCanvas.planeDistance = sharedDistance;
                    sharedCanvas.sortingOrder = sharedOrder;
                }
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                UnityEngine.Object.Destroy(target);
                UnityEngine.Object.Destroy(texture);
            }
        }

        private static MonoBehaviour Script(string gameObjectName, string typeName)
        {
            var gameObject = GameObject.Find(gameObjectName);
            Assert.That(gameObject, Is.Not.Null, $"Missing {gameObjectName}.");
            foreach (var component in gameObject.GetComponents<MonoBehaviour>())
            {
                if (component != null && component.GetType().Name == typeName) return component;
            }

            throw new AssertionException($"Missing {typeName} on {gameObjectName}.");
        }

        private static T Field<T>(MonoBehaviour target, string name)
        {
            return (T)target.GetType().GetField(name, Members).GetValue(target);
        }

        private static void Call(MonoBehaviour target, string name, params object[] args)
        {
            target.GetType().GetMethod(name, Members).Invoke(target, args);
        }

        private static void Click(GameObject panel, string name)
        {
            foreach (var button in panel.GetComponentsInChildren<Button>(true))
            {
                if (button.name != name) continue;
                Assert.That(button.gameObject.activeInHierarchy, Is.True);
                button.onClick.Invoke();
                return;
            }

            throw new AssertionException($"Missing {name} on {panel.name}.");
        }

        private static void MoveTo(Rigidbody2D body, float x, float y)
        {
            body.velocity = Vector2.zero;
            body.position = new Vector2(x, y);
            Physics2D.SyncTransforms();
        }

        private static IEnumerator WaitFor(Func<bool> condition, string error)
        {
            float deadline = Time.realtimeSinceStartup + 8f;
            while (!condition() && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(condition(), Is.True, error);
        }
    }
}