using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BlockInteractor))]
    public sealed class PlacementPreview : MonoBehaviour
    {
        private BlockInteractor interactor;
        private LineRenderer outline;
        private Material material;
        private static readonly Vector3[] Corners =
        {
            new Vector3(-1,-1,-1), new Vector3(1,-1,-1), new Vector3(1,-1,1),
            new Vector3(-1,-1,1), new Vector3(-1,-1,-1), new Vector3(-1,1,-1),
            new Vector3(1,1,-1), new Vector3(1,-1,-1), new Vector3(1,1,-1),
            new Vector3(1,1,1), new Vector3(1,-1,1), new Vector3(1,1,1),
            new Vector3(-1,1,1), new Vector3(-1,-1,1), new Vector3(-1,1,1),
            new Vector3(-1,1,-1)
        };

        private void Awake()
        {
            interactor = GetComponent<BlockInteractor>();
            var preview = new GameObject("Placement Preview");
            preview.transform.SetParent(transform, false);
            outline = preview.AddComponent<LineRenderer>();
            outline.useWorldSpace = true;
            outline.positionCount = Corners.Length;
            outline.startWidth = outline.endWidth = 0.035f;
            material = new Material(Shader.Find("Sprites/Default"));
            outline.sharedMaterial = material;
            outline.enabled = false;
        }

        private void Update()
        {
            if (!interactor.enabled || Cursor.lockState != CursorLockMode.Locked
                || !interactor.TryGetPlacementPreview(out var position, out var allowed))
            {
                outline.enabled = false;
                return;
            }

            outline.enabled = true;
            var color = allowed ? Color.green : Color.red;
            outline.startColor = outline.endColor = color;
            for (var index = 0; index < Corners.Length; index++)
                outline.SetPosition(index, position + Corners[index] * 0.51f);
        }

        private void OnDisable()
        {
            if (outline != null) outline.enabled = false;
        }

        private void OnDestroy()
        {
            if (material != null) Destroy(material);
            if (outline != null) Destroy(outline.gameObject);
        }
    }
}
