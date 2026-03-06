using System;
using BlackLedger.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackLedger.Combat
{
    public sealed class CombatCardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Text titleText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Button playButton;
        [SerializeField] private Image backgroundImage;

        private RectTransform rectTransform;
        private CardDefinitionSO definition;
        private Action<CombatCardView> onClick;
        private Action<CombatCardView, bool> onHoverChanged;

        private Vector2 basePosition;
        private float baseRotation;
        private bool hovered;
        private bool selected;

        private Vector2 targetPosition;
        private float targetScale = 1f;
        private float targetRotation;

        private float smoothSeconds = 0.08f;

        public RectTransform RectTransform => rectTransform;
        public CardDefinitionSO Definition => definition;

        private void Awake()
        {
            rectTransform = transform as RectTransform;
            backgroundImage ??= GetComponent<Image>();
            if (playButton != null)
            {
                playButton.onClick.AddListener(HandleClicked);
            }
        }

        private void Update()
        {
            if (rectTransform == null)
            {
                return;
            }

            float lerpFactor = smoothSeconds <= 0f ? 1f : Mathf.Clamp01(Time.deltaTime / smoothSeconds);
            rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, targetPosition, lerpFactor);
            rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, Vector3.one * targetScale, lerpFactor);

            Quaternion target = Quaternion.Euler(0f, 0f, targetRotation);
            rectTransform.localRotation = Quaternion.Slerp(rectTransform.localRotation, target, lerpFactor);
        }

        public void Initialize(
            CardDefinitionSO cardDefinition,
            Action<CombatCardView> clicked,
            Action<CombatCardView, bool> hoverChanged,
            float animationSeconds)
        {
            definition = cardDefinition;
            onClick = clicked;
            onHoverChanged = hoverChanged;
            smoothSeconds = animationSeconds;

            if (titleText != null)
            {
                titleText.text = definition != null ? definition.DisplayName : "Card";
            }

            if (descriptionText != null)
            {
                descriptionText.text = definition != null ? definition.Description : "";
            }

            RefreshTint();
        }

        public void SetLayoutPose(Vector2 anchoredPosition, float zRotation)
        {
            basePosition = anchoredPosition;
            baseRotation = zRotation;
            RebuildTargets();
        }

        public void SetHovered(bool value, float lift, float scale)
        {
            hovered = value;
            RebuildTargets(lift, scale);
        }

        public void SetSelected(bool value)
        {
            selected = value;
            RebuildTargets(32f, 1.12f);
            RefreshTint();
        }

        public void SnapNow()
        {
            rectTransform.anchoredPosition = targetPosition;
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, targetRotation);
            rectTransform.localScale = Vector3.one * targetScale;
        }

        public void OverridePose(Vector2 anchoredPosition, float zRotation, float scale)
        {
            targetPosition = anchoredPosition;
            targetRotation = zRotation;
            targetScale = scale;
        }

        public void SetInteractable(bool interactable)
        {
            if (playButton != null)
            {
                playButton.interactable = interactable;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            onHoverChanged?.Invoke(this, true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            onHoverChanged?.Invoke(this, false);
        }

        private void HandleClicked()
        {
            onClick?.Invoke(this);
        }

        private void RebuildTargets(float hoverLift = 0f, float hoverScale = 1f)
        {
            float selectedLift = selected ? 18f : 0f;
            float selectedScale = selected ? 1.06f : 1f;
            float combinedLift = selectedLift + (hovered ? hoverLift : 0f);
            float combinedScale = selectedScale * (hovered ? hoverScale : 1f);
            targetPosition = basePosition + Vector2.up * combinedLift;
            targetScale = combinedScale;
            targetRotation = hovered ? 0f : baseRotation;
        }

        private void RefreshTint()
        {
            if (backgroundImage == null)
            {
                return;
            }

            backgroundImage.color = selected
                ? new Color(0.36f, 0.28f, 0.18f, 0.98f)
                : new Color(0.18f, 0.16f, 0.19f, 0.95f);
        }
    }
}
