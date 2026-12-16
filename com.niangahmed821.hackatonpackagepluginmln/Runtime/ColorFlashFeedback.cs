using System;
using UnityEngine;

namespace MLNFeedbacks
{
    // MaterialPropertyBlock : le matériau n'est jamais copié ni modifié.
    [Serializable, FeedbackName("Color Flash", "Matériau")]
    public class ColorFlashFeedback : Feedback
    {
        [Tooltip("Couleur du flash.")]
        public Color flashColor = Color.white;

        [NonSerialized] Renderer _renderer;
        [NonSerialized] MaterialPropertyBlock _block;
        [NonSerialized] Color _startColor;
        [NonSerialized] int _propertyId;

        public ColorFlashFeedback()
        {
            duration = 0.35f;
            curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.1f, 1f), new Keyframe(1f, 0f));
        }

        protected override void OnStart()
        {
            _renderer = transform.GetComponent<Renderer>();
            Material material = _renderer != null ? _renderer.sharedMaterial : null;

            // _BaseColor en URP / HDRP, _Color dans le pipeline classique.
            string property = material == null ? null
                : material.HasProperty("_BaseColor") ? "_BaseColor"
                : material.HasProperty("_Color") ? "_Color"
                : null;

            if (property == null)
            {
                _renderer = null;
                Debug.LogWarning($"[MLN-AH Feedbacks] Color Flash : aucun Renderer avec une couleur sur « {transform.name} ».", transform);
                return;
            }

            _block ??= new MaterialPropertyBlock();
            _propertyId = Shader.PropertyToID(property);
            _startColor = material.GetColor(_propertyId);
        }

        protected override void Animate(float value) => ApplyColor(Color.LerpUnclamped(_startColor, flashColor, value));

        protected override void ResetState() => ApplyColor(_startColor);

        public override string ConfigurationProblem(GameObject owner) =>
            owner.GetComponent<Renderer>() == null ? "Il faut un Renderer sur l'objet (un MeshRenderer, par exemple)." : null;

        void ApplyColor(Color color)
        {
            if (_renderer == null)
                return;

            _renderer.GetPropertyBlock(_block);
            _block.SetColor(_propertyId, color);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
