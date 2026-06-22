using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Tags runtime-built Canvas so stale UI (e.g. old Game Over remove-ads link) can be rebuilt.
    /// </summary>
    public class RuntimeUiBuildVersion : MonoBehaviour
    {
        public const int Current = 6;

        [SerializeField] private int version = Current;

        public int Version => version;
    }
}
