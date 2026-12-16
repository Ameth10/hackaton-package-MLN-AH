using System;
using UnityEngine;

namespace MLNFeedbacks
{
    [Serializable, FeedbackName("Shake", "Transforms")]
    public class ShakeFeedback : Feedback
    {
        [Tooltip("Distance maximale du tremblement.")]
        public float strength = 0.1f;

        [NonSerialized] Vector3 _startPosition;

        public ShakeFeedback()
        {
            duration = 0.25f;
            curve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        }

        protected override void OnStart() => _startPosition = transform.localPosition;

        protected override void Animate(float value) =>
            transform.localPosition = _startPosition + UnityEngine.Random.insideUnitSphere * (strength * value);

        protected override void ResetState() => transform.localPosition = _startPosition;
    }
}
