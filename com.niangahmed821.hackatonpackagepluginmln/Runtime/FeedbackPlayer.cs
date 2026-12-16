using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
#if MLN_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MLNFeedbacks
{
    [DisallowMultipleComponent]
    [AddComponentMenu("MLN-AH Feedbacks/Feedback Player")]
    public class FeedbackPlayer : MonoBehaviour
    {
        public static bool GlobalEnabled = true;

        [SerializeReference] public List<Feedback> feedbacks = new List<Feedback>();
        public UnityEvent onPlay = new UnityEvent();

        public void Play()
        {
            if (!GlobalEnabled || !isActiveAndEnabled)
                return;

            foreach (Feedback feedback in feedbacks)
                feedback?.Play(this);

            onPlay.Invoke();
        }

        public void Stop()
        {
            foreach (Feedback feedback in feedbacks)
                feedback?.Stop();
        }

        public T Get<T>() where T : Feedback => feedbacks.OfType<T>().FirstOrDefault();

        public T Add<T>() where T : Feedback, new()
        {
            var feedback = new T();
            feedbacks.Add(feedback);
            return feedback;
        }

        void Update()
        {
            if (ClickedThisFrame(out Vector2 mousePosition) && Camera.main != null
                && Physics.Raycast(Camera.main.ScreenPointToRay(mousePosition), out RaycastHit hit)
                && hit.transform.IsChildOf(transform))
                Play();
        }

        void OnDisable() => Stop();

        // Nouvel Input System s'il est installé, sinon l'ancien.
        static bool ClickedThisFrame(out Vector2 position)
        {
#if MLN_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            position = mouse != null ? mouse.position.ReadValue() : default;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
            position = Input.mousePosition;
            return Input.GetMouseButtonDown(0);
#endif
        }
    }
}
