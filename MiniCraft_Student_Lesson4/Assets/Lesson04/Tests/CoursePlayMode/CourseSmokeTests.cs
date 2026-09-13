using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MiniCraft.Course.Tests
{
    public sealed class CourseSmokeTests
    {
        [UnityTest]
        public IEnumerator MiniCraftScene_LoadsAndRunsForTwoFrames()
        {
            SceneManager.LoadScene("MiniCraft");
            yield return null;
            yield return null;

            Assert.That(Object.FindFirstObjectByType<FirstPersonController>(), Is.Not.Null);
            Assert.That(Camera.main, Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<MiniCraftGame>(), Is.Not.Null);
            Assert.That(Object.FindFirstObjectByType<HotbarView>(), Is.Not.Null);
            Assert.That(
                Object.FindObjectsByType<Block>(FindObjectsSortMode.None).Any(),
                Is.True);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
