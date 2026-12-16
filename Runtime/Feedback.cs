using System;
using System.Collections;
using UnityEngine;

namespace MLNFeedbacks
{
    // Base de tous les feedbacks : un effet n'écrit que Animate() et ResetState().
    [Serializable]
    public abstract class Feedback
    {
        [Tooltip("Attente avant le début de l'effet, en secondes.")]
        [Min(0f)] public float delay = 0f;

        [Tooltip("Durée de l'effet, en secondes.")]
        [Min(0.01f)] public float duration = 0.3f;

        [Tooltip("Force de l'effet (1 = normal, 2 = deux fois plus fort).")]
        [Min(0f)] public float intensity = 1f;

        [Tooltip("Forme de l'effet dans le temps.")]
        public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0f));

        [NonSerialized] MonoBehaviour _host;
        [NonSerialized] Coroutine _routine;
        [NonSerialized] bool _started;

        protected Transform transform => _host.transform;

        public void Play(MonoBehaviour host)
        {
            if (host == null || !host.isActiveAndEnabled)
                return;

            Stop();
            _host = host;
            _routine = host.StartCoroutine(PlayRoutine());
        }

        public void Stop()
        {
            if (_routine == null)
                return;

            if (_host != null)
                _host.StopCoroutine(_routine);
            _routine = null;

            if (_started)
            {
                _started = false;
                ResetState();
            }
        }

        IEnumerator PlayRoutine()
        {
            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            OnStart();
            _started = true;

            for (float t = 0f; t < 1f; )
            {
                t = Mathf.Min(1f, t + Time.deltaTime / duration);
                Animate(curve.Evaluate(t) * intensity);
                yield return null;
            }

            ResetState();
            _started = false;
            _routine = null;
        }

        protected virtual void OnStart() { }

        protected abstract void Animate(float value);

        protected abstract void ResetState();

        // Message affiché dans l'Inspector si le feedback est mal configuré (null = tout va bien).
        public virtual string ConfigurationProblem(GameObject owner) => null;
    }
}
