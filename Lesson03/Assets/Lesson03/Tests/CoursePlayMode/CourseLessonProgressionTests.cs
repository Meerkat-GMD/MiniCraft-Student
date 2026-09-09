using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MiniCraft.Course.Tests
{
    public sealed class CourseLessonProgressionTests
    {
        private static void Set(object target, string name, object value) =>
            target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);

        [UnityTest]
        public IEnumerator LessonThreeStartsWithLessonTwoMiningStillWorking()
        {
            var cameraObject = new GameObject("Progression test camera");
            var interactionObject = new GameObject("Progression test interactor");
            var blockObject = GameObject.CreatePrimitive(PrimitiveType.Cube);

            try
            {
                var camera = cameraObject.AddComponent<Camera>();
                var interactor = interactionObject.AddComponent<BlockInteractor>();
                blockObject.transform.position = new Vector3(0f, 0f, 3f);
                blockObject.layer = 8;
                blockObject.AddComponent<Block>();

                Set(interactor, "viewCamera", camera);
                Set(interactor, "blockMask", (LayerMask)(1 << 8));
                Physics.SyncTransforms();

                Assert.That(interactor.TryMineTarget(), Is.True,
                    "Lesson03 must retain the working mining behavior completed in Lesson02.");
                Assert.That(blockObject.activeSelf, Is.False,
                    "The mined block must disappear immediately, before Lesson03 inventory collection is implemented.");

                yield return null;
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(interactionObject);
                Object.DestroyImmediate(blockObject);
            }
        }
    }
}
