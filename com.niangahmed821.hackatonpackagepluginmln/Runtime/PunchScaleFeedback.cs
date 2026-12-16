using System;
using UnityEngine;

namespace MLNFeedbacks
{
    [Serializable, FeedbackName("Punch Scale", "Transforms")]
    public class PunchScaleFeedback : Feedback
    {
        [Tooltip("Agrandissement maximal (0.3 = +30 %).")]
        public float strength = 0.3f;

        [NonSerialized] Vector3 _startScale;

        public PunchScaleFeedback()
        {
            duration = 0.4f;
            curve = new AnimationCurve(
                new Keyframe(0f, 0f), new Keyframe(0.25f, 1f), new Keyframe(0.55f, -0.3f),
                new Keyframe(0.8f, 0.1f), new Keyframe(1f, 0f));
        }

        protected override void OnStart() => _startScale = transform.localScale;

        protected override void Animate(float value) => transform.localScale = _startScale * (1f + value * strength);

        protected override void ResetState() => transform.localScale = _startScale;
    }
}
