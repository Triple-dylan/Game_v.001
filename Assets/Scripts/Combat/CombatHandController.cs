using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class CombatHandController : MonoBehaviour
    {
        [SerializeField] private RectTransform handRoot;
        [SerializeField] private RectTransform playPoint;
        [SerializeField] private RectTransform discardPoint;
        [SerializeField] private CombatCardView cardPrefab;

        private readonly List<CombatCardView> cards = new();
        private readonly HashSet<CombatCardView> selectedNormals = new();
        private CombatCardView hoveredCard;
        private CombatCardView selectedSkill;
        private Action onSelectionChanged;
        private bool isBusy;
        private bool inputEnabled = true;

        private GameConfigSO Config => BlackLedger.Systems.GameBootstrap.Services.Config;

        public void Configure(RectTransform root, RectTransform centerPoint, RectTransform discardTarget, CombatCardView prefab)
        {
            handRoot = root;
            playPoint = centerPoint;
            discardPoint = discardTarget;
            cardPrefab = prefab;
        }

        public void Initialize(IReadOnlyList<CardDefinitionSO> startingCards, Action selectionChanged)
        {
            ClearHand();
            onSelectionChanged = selectionChanged;

            if (startingCards == null || cardPrefab == null || handRoot == null)
            {
                return;
            }

            PopulateHand(startingCards, true);
        }

        public bool HasCards => cards.Count > 0;
        public int SelectedNormalCount => selectedNormals.Count;
        public bool HasSelectedSkill => selectedSkill != null;

        private void LateUpdate()
        {
            if (isBusy)
            {
                return;
            }

            LayoutCards(false);
        }

        private void HandleHoverChanged(CombatCardView card, bool isHovered)
        {
            if (isBusy)
            {
                return;
            }

            hoveredCard = isHovered ? card : hoveredCard == card ? null : hoveredCard;

            for (int i = 0; i < cards.Count; i++)
            {
                CombatCardView current = cards[i];
                bool hoverThis = current == hoveredCard;
                current.SetHovered(hoverThis, Config.hoverLift, Config.hoverScale);

                if (hoverThis)
                {
                    current.transform.SetAsLastSibling();
                }
            }
        }

        private void HandleCardClicked(CombatCardView selected)
        {
            if (isBusy || !inputEnabled || selected == null || !cards.Contains(selected))
            {
                return;
            }

            CardDefinitionSO definition = selected.Definition;
            if (definition == null)
            {
                return;
            }

            if (definition.IsPlayingCard)
            {
                if (selectedNormals.Contains(selected))
                {
                    selectedNormals.Remove(selected);
                    selected.SetSelected(false);
                }
                else
                {
                    selectedNormals.Add(selected);
                    selected.SetSelected(true);
                }
            }
            else if (definition.IsSkillCard)
            {
                if (selectedSkill == selected)
                {
                    selectedSkill = null;
                    selected.SetSelected(false);
                }
                else
                {
                    if (selectedSkill != null)
                    {
                        selectedSkill.SetSelected(false);
                    }

                    selectedSkill = selected;
                    selected.SetSelected(true);
                }
            }

            onSelectionChanged?.Invoke();
        }

        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            SetInteractable(enabled);
        }

        public void SetHand(IReadOnlyList<CardDefinitionSO> handCards)
        {
            ClearHand();
            if (handCards == null)
            {
                return;
            }

            PopulateHand(handCards, true);
            onSelectionChanged?.Invoke();
        }

        public List<int> GetSelectedNormalIndices()
        {
            List<int> indices = new();
            for (int i = 0; i < cards.Count; i++)
            {
                if (selectedNormals.Contains(cards[i]))
                {
                    indices.Add(i);
                }
            }

            return indices;
        }

        public int GetSelectedSkillIndex()
        {
            if (selectedSkill == null)
            {
                return -1;
            }

            return cards.IndexOf(selectedSkill);
        }

        public List<int> GetAllSelectedIndices()
        {
            List<int> all = GetSelectedNormalIndices();
            int skillIndex = GetSelectedSkillIndex();
            if (skillIndex >= 0)
            {
                all.Add(skillIndex);
            }

            return all;
        }

        public void ClearSelection()
        {
            if (selectedSkill != null)
            {
                selectedSkill.SetSelected(false);
                selectedSkill = null;
            }

            foreach (CombatCardView normal in selectedNormals)
            {
                if (normal != null)
                {
                    normal.SetSelected(false);
                }
            }

            selectedNormals.Clear();
            onSelectionChanged?.Invoke();
        }

        public IEnumerator AnimateSelectedToDiscard(IReadOnlyList<int> normalIndices, int skillIndex)
        {
            List<int> selection = new();
            if (normalIndices != null)
            {
                selection.AddRange(normalIndices);
            }

            if (skillIndex >= 0)
            {
                selection.Add(skillIndex);
            }

            selection = selection.Distinct().Where(IsValidIndex).ToList();
            if (selection.Count == 0)
            {
                yield break;
            }

            isBusy = true;
            SetInteractable(false);
            hoveredCard = null;

            List<CombatCardView> selectedViews = selection.Select(index => cards[index]).ToList();
            List<Vector2> startPositions = selectedViews.Select(view => view.RectTransform.anchoredPosition).ToList();
            List<float> startRotations = selectedViews.Select(view => view.RectTransform.localEulerAngles.z).ToList();
            for (int i = 0; i < selectedViews.Count; i++)
            {
                selectedViews[i].transform.SetAsLastSibling();
            }

            Vector2 playTarget = playPoint != null ? playPoint.anchoredPosition : new Vector2(0f, 120f);
            float playSeconds = Mathf.Max(0.01f, Config.playAnimSeconds);
            for (float t = 0f; t < playSeconds; t += Time.deltaTime)
            {
                float normalized = Mathf.Clamp01(t / playSeconds);
                for (int i = 0; i < selectedViews.Count; i++)
                {
                    Vector2 offset = new((i - selectedViews.Count * 0.5f) * 24f, i * 8f);
                    selectedViews[i].OverridePose(
                        Vector2.Lerp(startPositions[i], playTarget + offset, normalized),
                        Mathf.Lerp(startRotations[i], 0f, normalized),
                        Mathf.Lerp(1f, 1.14f, normalized));
                }

                yield return null;
            }

            Vector2 discardTarget = discardPoint != null ? discardPoint.anchoredPosition : new Vector2(460f, -280f);
            float discardSeconds = Mathf.Max(0.01f, Config.discardAnimSeconds);
            for (float t = 0f; t < discardSeconds; t += Time.deltaTime)
            {
                float normalized = Mathf.Clamp01(t / discardSeconds);
                for (int i = 0; i < selectedViews.Count; i++)
                {
                    selectedViews[i].OverridePose(
                        Vector2.Lerp(playTarget, discardTarget, normalized),
                        Mathf.Lerp(0f, -18f, normalized),
                        Mathf.Lerp(1.14f, 0.72f, normalized));
                }

                yield return null;
            }

            isBusy = false;
        }

        public int CountNormalCardsInHand()
        {
            int count = 0;
            for (int i = 0; i < cards.Count; i++)
            {
                CardDefinitionSO card = cards[i].Definition;
                if (card != null && card.IsPlayingCard)
                {
                    count += 1;
                }
            }

            return count;
        }

        private bool IsValidIndex(int index)
        {
            return index >= 0 && index < cards.Count;
        }

        private void LayoutCards(bool snap)
        {
            if (cards.Count == 0)
            {
                return;
            }

            float cardCountMinusOne = Mathf.Max(1f, cards.Count - 1f);
            float halfArc = Config.handArcDegrees * 0.5f;

            for (int i = 0; i < cards.Count; i++)
            {
                float normalized = cards.Count == 1 ? 0f : (i / cardCountMinusOne) * 2f - 1f;
                float x = normalized * Config.handSpacing;
                float y = -Mathf.Abs(normalized) * (Config.handSpacing * 0.2f);
                float zRotation = -normalized * halfArc;

                CombatCardView card = cards[i];
                card.SetLayoutPose(new Vector2(x, y), zRotation);

                bool hoverThis = card == hoveredCard;
                card.SetHovered(hoverThis, Config.hoverLift, Config.hoverScale);

                if (snap)
                {
                    card.SnapNow();
                }
            }
        }

        private void ClearHand()
        {
            selectedNormals.Clear();
            selectedSkill = null;
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i] != null)
                {
                    Destroy(cards[i].gameObject);
                }
            }

            cards.Clear();
            hoveredCard = null;
            isBusy = false;
        }

        private void SetInteractable(bool value)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                cards[i].SetInteractable(value);
            }
        }

        private void PopulateHand(IReadOnlyList<CardDefinitionSO> handCards, bool snap)
        {
            for (int i = 0; i < handCards.Count; i++)
            {
                CardDefinitionSO definition = handCards[i];
                CombatCardView view = Instantiate(cardPrefab, handRoot);
                view.Initialize(definition, HandleCardClicked, HandleHoverChanged, Config.hoverAnimSeconds);
                cards.Add(view);
            }

            LayoutCards(snap);
        }
    }
}
