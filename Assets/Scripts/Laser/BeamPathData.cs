using System.Collections.Generic;
using UnityEngine;

namespace ThreeDLazors
{
    [System.Serializable]
    public struct BeamSegment
    {
        public Vector3 Start;
        public Vector3 End;
        public Color Color;
    }

    public class BeamPathData
    {
        public List<BeamSegment> Segments = new List<BeamSegment>();
        public bool TargetReached;

        public void AddSegment(Vector3 start, Vector3 end, Color color)
        {
            Segments.Add(new BeamSegment { Start = start, End = end, Color = color });
        }
    }
}
