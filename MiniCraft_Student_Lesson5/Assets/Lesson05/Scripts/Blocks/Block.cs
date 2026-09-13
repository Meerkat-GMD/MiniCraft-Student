using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    public sealed class Block : MonoBehaviour
    {
        [SerializeField] private BlockType type = BlockType.Dirt;
        [SerializeField] private bool isBreakable = true;

        public BlockType Type => type;

        public bool IsBreakable => isBreakable;

#if UNITY_EDITOR
        public void Configure(BlockType blockType, bool canBreak)
        {
            type = blockType;
            isBreakable = canBreak;
        }
#endif
    }
}
