using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace BlackLedger.Hub
{
    public sealed class CharacterCreatorController : MonoBehaviour
    {
        [SerializeField] private GameObject[] bodyVariants;
        [SerializeField] private GameObject[] hairVariants;
        [SerializeField] private Renderer[] skinRenderers;
        [SerializeField] private CharacterPresetSO[] presets;
        [SerializeField] private Text bodyTypeLabel;
        [SerializeField] private Text hairStyleLabel;
        [SerializeField] private Text skinToneLabel;
        [SerializeField] private Text presetLabel;
        [SerializeField] private string[] bodyTypeLabels = { "Body A", "Body B" };
        [SerializeField] private string[] hairStyleLabels = { "Short", "Long" };
        [SerializeField] private string[] skinToneLabels = { "Tone I", "Tone II", "Tone III", "Tone IV" };
        [SerializeField] private Color[] skinTones =
        {
            new(0.85f, 0.72f, 0.62f),
            new(0.72f, 0.56f, 0.44f),
            new(0.55f, 0.41f, 0.31f),
            new(0.38f, 0.29f, 0.22f),
        };

        private int activePresetIndex;

        public void SetBodyTypeA() => SetBodyType(BodyType.A);
        public void SetBodyTypeB() => SetBodyType(BodyType.B);
        public void SetHairShort() => SetHairIndex(0);
        public void SetHairLong() => SetHairIndex(1);
        public void SetSkinTone0() => SetSkinToneIndex(0);
        public void SetSkinTone1() => SetSkinToneIndex(1);
        public void SetSkinTone2() => SetSkinToneIndex(2);
        public void SetSkinTone3() => SetSkinToneIndex(3);

        public void NextBodyType()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            BodyType current = GameBootstrap.Services.CharacterCreator.Selection.bodyType;
            SetBodyType(current == BodyType.A ? BodyType.B : BodyType.A);
        }

        public void PreviousBodyType()
        {
            NextBodyType();
        }

        public void NextHairStyle()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            CharacterSelectionData selection = GameBootstrap.Services.CharacterCreator.Selection;
            int count = Mathf.Max(1, hairVariants.Length);
            int next = (selection.hairIndex + 1) % count;
            SetHairIndex(next);
        }

        public void PreviousHairStyle()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            CharacterSelectionData selection = GameBootstrap.Services.CharacterCreator.Selection;
            int count = Mathf.Max(1, hairVariants.Length);
            int next = (selection.hairIndex - 1 + count) % count;
            SetHairIndex(next);
        }

        public void NextSkinTone()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            CharacterSelectionData selection = GameBootstrap.Services.CharacterCreator.Selection;
            int count = Mathf.Max(1, skinTones.Length);
            int next = (selection.skinToneIndex + 1) % count;
            SetSkinToneIndex(next);
        }

        public void PreviousSkinTone()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            CharacterSelectionData selection = GameBootstrap.Services.CharacterCreator.Selection;
            int count = Mathf.Max(1, skinTones.Length);
            int next = (selection.skinToneIndex - 1 + count) % count;
            SetSkinToneIndex(next);
        }

        public void RandomizeAppearance()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            CharacterSelectionData randomized = new()
            {
                bodyType = Random.value > 0.5f ? BodyType.B : BodyType.A,
                hairIndex = Random.Range(0, Mathf.Max(1, hairVariants.Length)),
                skinToneIndex = Random.Range(0, Mathf.Max(1, skinTones.Length)),
            };

            GameBootstrap.Services.CharacterCreator.SetSelection(randomized);
            ApplyFromService();
        }

        public void NextPreset()
        {
            if (presets == null || presets.Length == 0)
            {
                return;
            }

            activePresetIndex = (activePresetIndex + 1) % presets.Length;
            ApplyPresetByIndex(activePresetIndex);
        }

        public void PreviousPreset()
        {
            if (presets == null || presets.Length == 0)
            {
                return;
            }

            activePresetIndex = (activePresetIndex - 1 + presets.Length) % presets.Length;
            ApplyPresetByIndex(activePresetIndex);
        }

        public void ApplyPreset0() => ApplyPresetByIndex(0);
        public void ApplyPreset1() => ApplyPresetByIndex(1);
        public void ApplyPreset2() => ApplyPresetByIndex(2);

        public void ApplyPresetByIndex(int presetIndex)
        {
            if (GameBootstrap.Services == null || presets == null || presets.Length == 0)
            {
                return;
            }

            int clamped = Mathf.Clamp(presetIndex, 0, presets.Length - 1);
            CharacterPresetSO preset = presets[clamped];
            if (preset == null)
            {
                return;
            }

            activePresetIndex = clamped;
            CharacterSelectionData selection = preset.ToSelection();
            selection.hairIndex = Mathf.Clamp(selection.hairIndex, 0, Mathf.Max(0, hairVariants.Length - 1));
            selection.skinToneIndex = Mathf.Clamp(selection.skinToneIndex, 0, Mathf.Max(0, skinTones.Length - 1));

            GameBootstrap.Services.CharacterCreator.SetSelection(selection);
            ApplyFromService();
        }

        public void SetBodyType(BodyType bodyType)
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            GameBootstrap.Services.CharacterCreator.SetBodyType(bodyType);
            ApplyFromService();
        }

        public void SetHairIndex(int index)
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            int clamped = Mathf.Clamp(index, 0, Mathf.Max(0, hairVariants.Length - 1));
            GameBootstrap.Services.CharacterCreator.SetHairIndex(clamped);
            ApplyFromService();
        }

        public void SetSkinToneIndex(int index)
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            int clamped = Mathf.Clamp(index, 0, Mathf.Max(0, skinTones.Length - 1));
            GameBootstrap.Services.CharacterCreator.SetSkinToneIndex(clamped);
            ApplyFromService();
        }

        public void ApplyFromService()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            CharacterSelectionData selection = GameBootstrap.Services.CharacterCreator.Selection;

            SetActiveIndex(bodyVariants, selection.bodyType == BodyType.B ? 1 : 0);
            SetActiveIndex(hairVariants, Mathf.Clamp(selection.hairIndex, 0, Mathf.Max(0, hairVariants.Length - 1)));

            int skinIndex = Mathf.Clamp(selection.skinToneIndex, 0, Mathf.Max(0, skinTones.Length - 1));
            for (int i = 0; i < skinRenderers.Length; i++)
            {
                Renderer rendererTarget = skinRenderers[i];
                if (rendererTarget == null || rendererTarget.material == null)
                {
                    continue;
                }

                if (rendererTarget.material.HasProperty("_BaseColor"))
                {
                    rendererTarget.material.SetColor("_BaseColor", skinTones[skinIndex]);
                }
                else if (rendererTarget.material.HasProperty("_Color"))
                {
                    rendererTarget.material.SetColor("_Color", skinTones[skinIndex]);
                }
            }

            RefreshLabels(selection);
        }

        private void RefreshLabels(CharacterSelectionData selection)
        {
            if (bodyTypeLabel != null)
            {
                int idx = selection.bodyType == BodyType.B ? 1 : 0;
                bodyTypeLabel.text = ResolveLabel(bodyTypeLabels, idx, $"Body {selection.bodyType}");
            }

            if (hairStyleLabel != null)
            {
                hairStyleLabel.text = ResolveLabel(hairStyleLabels, selection.hairIndex, $"Hair {selection.hairIndex + 1}");
            }

            if (skinToneLabel != null)
            {
                skinToneLabel.text = ResolveLabel(skinToneLabels, selection.skinToneIndex, $"Tone {selection.skinToneIndex + 1}");
            }

            if (presetLabel != null)
            {
                presetLabel.text = presets != null && presets.Length > 0 && presets[Mathf.Clamp(activePresetIndex, 0, presets.Length - 1)] != null
                    ? presets[Mathf.Clamp(activePresetIndex, 0, presets.Length - 1)].DisplayName
                    : "Manual";
            }
        }

        private static string ResolveLabel(string[] labels, int index, string fallback)
        {
            if (labels == null || labels.Length == 0)
            {
                return fallback;
            }

            if (index >= 0 && index < labels.Length && !string.IsNullOrWhiteSpace(labels[index]))
            {
                return labels[index];
            }

            return fallback;
        }

        private static void SetActiveIndex(GameObject[] options, int activeIndex)
        {
            for (int i = 0; i < options.Length; i++)
            {
                if (options[i] != null)
                {
                    options[i].SetActive(i == activeIndex);
                }
            }
        }
    }
}
