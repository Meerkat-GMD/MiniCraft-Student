using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BlockInteractor))]
    public sealed class MiningController : MonoBehaviour
    {
        private readonly MiningProgress progress = new MiningProgress();
        private readonly MiningTool tool = new MiningTool();
        private BlockInteractor interactor;
        private string targetName = string.Empty;

        private void Awake()
        {
            interactor = GetComponent<BlockInteractor>();
        }

        private void Update()
        {
            if (interactor.enabled && Time.timeScale > 0f && Cursor.lockState == CursorLockMode.Locked)
            {
                if (Input.GetKeyDown(KeyCode.T)) { tool.Toggle(); Cancel(); }
                if (Input.GetKeyDown(KeyCode.R)) { tool.Repair(); Cancel(); }
            }
            if (!interactor.enabled || Time.timeScale == 0f
                || Cursor.lockState != CursorLockMode.Locked
                || Input.GetKeyDown(KeyCode.Escape) || !Input.GetMouseButton(0) || !tool.CanUse)
            {
                Cancel();
                return;
            }

            if (!interactor.TryGetTarget(out _, out var block) || !block.IsBreakable)
            {
                Cancel();
                return;
            }

            targetName = block.Type.ToString();
            var duration = tool.DurationFor(block.Type);
            if (progress.Advance(block.GetInstanceID(), duration, Time.deltaTime))
            {
                if (interactor.TryMineTarget()) tool.ConsumeUse();
                Cancel();
            }
        }

        private void Cancel()
        {
            progress.Cancel();
            targetName = string.Empty;
        }

        private void OnDisable()
        {
            Cancel();
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(Screen.width * 0.5f - 180f, Screen.height - 100f, 450f, 25f),
                (tool.UsingPickaxe ? "Pickaxe " + tool.Durability + "/10" : "Hands")
                + " | T: switch | R: repair" + (tool.CanUse ? "" : " | BROKEN"));
            if (progress.Fraction <= 0f) return;
            var x = Screen.width * 0.5f - 100f;
            var y = Screen.height * 0.5f + 35f;
            GUI.Box(new Rect(x, y, 200f, 24f), string.Empty);
            var previous = GUI.color;
            GUI.color = Color.green;
            GUI.DrawTexture(new Rect(x + 2f, y + 2f, 196f * progress.Fraction, 20f), Texture2D.whiteTexture);
            GUI.color = previous;
            GUI.Label(new Rect(x, y + 25f, 230f, 25f), "Mining " + targetName);
        }
    }
}
