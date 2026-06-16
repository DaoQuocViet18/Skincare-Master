using UnityEngine;

namespace Game.Systems.Interaction
{
    public interface IScratchable
    {
        void ApplyScratch(Vector3 worldPosition, float worldRadius);

        void ApplyScratchSegment(Vector3 startFramePos, Vector3 endFramePos, float worldRadius);
    }
}