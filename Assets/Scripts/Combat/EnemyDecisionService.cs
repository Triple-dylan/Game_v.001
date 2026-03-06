using System.Collections.Generic;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class EnemyDecisionService
    {
        public readonly struct DecisionTuning
        {
            public DecisionTuning(float aggressionMultiplier, float sustainMultiplier, float controlMultiplier, float skillBias)
            {
                AggressionMultiplier = Mathf.Max(0.1f, aggressionMultiplier);
                SustainMultiplier = Mathf.Max(0.1f, sustainMultiplier);
                ControlMultiplier = Mathf.Max(0.1f, controlMultiplier);
                SkillBias = skillBias;
            }

            public float AggressionMultiplier { get; }
            public float SustainMultiplier { get; }
            public float ControlMultiplier { get; }
            public float SkillBias { get; }

            public static DecisionTuning Default => new(1f, 1f, 1f, 0.15f);
        }

        public sealed class EnemyDecision
        {
            public readonly List<int> selectedNormalIndices = new();
            public int selectedSkillIndex = -1;
            public float score;
            public bool IsPlayable => selectedNormalIndices.Count > 0;
        }

        private readonly CombatRulesService rulesService;

        public EnemyDecisionService(CombatRulesService rules)
        {
            rulesService = rules;
        }

        public EnemyDecision ChooseDecision(
            IReadOnlyList<CardDefinitionSO> hand,
            GameConfigSO config,
            EnemyArchetypeProfileSO archetype)
        {
            return ChooseDecision(hand, config, archetype, DecisionTuning.Default);
        }

        public EnemyDecision ChooseDecision(
            IReadOnlyList<CardDefinitionSO> hand,
            GameConfigSO config,
            EnemyArchetypeProfileSO archetype,
            DecisionTuning tuning)
        {
            EnemyDecision best = new();
            if (hand == null || config == null)
            {
                return best;
            }

            List<int> normalIndices = new();
            List<int> skillIndices = new();
            for (int i = 0; i < hand.Count; i++)
            {
                CardDefinitionSO card = hand[i];
                if (card == null)
                {
                    continue;
                }

                if (card.IsPlayingCard)
                {
                    normalIndices.Add(i);
                }
                else if (card.IsSkillCard)
                {
                    skillIndices.Add(i);
                }
            }

            int requiredNormals = Mathf.Max(1, config.normalCardsPerPlay);
            if (normalIndices.Count < requiredNormals)
            {
                return best;
            }

            float aggression = archetype != null ? Mathf.Max(0.1f, archetype.AggressionWeight) : 1f;
            float sustain = archetype != null ? Mathf.Max(0.1f, archetype.SustainWeight) : 1f;
            float control = archetype != null ? Mathf.Max(0.1f, archetype.ControlWeight) : 1f;
            aggression *= tuning.AggressionMultiplier;
            sustain *= tuning.SustainMultiplier;
            control *= tuning.ControlMultiplier;

            List<int[]> combinations = BuildIndexCombinations(normalIndices, requiredNormals);
            for (int c = 0; c < combinations.Count; c++)
            {
                int[] combo = combinations[c];
                List<CardDefinitionSO> normals = new(combo.Length);
                for (int n = 0; n < combo.Length; n++)
                {
                    normals.Add(hand[combo[n]]);
                }

                EvaluateCandidate(normals, null, combo, -1, config, aggression, sustain, control, tuning.SkillBias, ref best);

                for (int s = 0; s < skillIndices.Count; s++)
                {
                    int skillIndex = skillIndices[s];
                    CardDefinitionSO skill = hand[skillIndex];
                    EvaluateCandidate(normals, skill, combo, skillIndex, config, aggression, sustain, control, tuning.SkillBias, ref best);
                }
            }

            return best;
        }

        private void EvaluateCandidate(
            IReadOnlyList<CardDefinitionSO> normals,
            CardDefinitionSO skill,
            IReadOnlyList<int> normalIndices,
            int skillIndex,
            GameConfigSO config,
            float aggression,
            float sustain,
            float control,
            float skillBias,
            ref EnemyDecision best)
        {
            if (!rulesService.ValidatePlay(normals, skill, config, out _))
            {
                return;
            }

            CombatRulesService.ActionResolution resolved = rulesService.Resolve(normals, skill, config);
            float score = resolved.finalDamage * aggression;
            score += resolved.heal * sustain;
            score += resolved.shield * sustain * 0.75f;
            score += resolved.enemyDamageDownFlat * control * 0.8f;
            score += resolved.enemyDamageDownPercent * control * 10f;
            score += resolved.cardsToDraw * 0.4f;
            score += resolved.createRandomNormalToDiscard * 0.2f;
            score += resolved.createRandomSkillToDiscard * 0.3f;

            if (skill != null)
            {
                score += skillBias;
            }

            if (score <= best.score && best.IsPlayable)
            {
                return;
            }

            best = new EnemyDecision
            {
                selectedSkillIndex = skillIndex,
                score = score,
            };

            for (int i = 0; i < normalIndices.Count; i++)
            {
                best.selectedNormalIndices.Add(normalIndices[i]);
            }
        }

        private static List<int[]> BuildIndexCombinations(IReadOnlyList<int> source, int size)
        {
            List<int[]> result = new();
            int[] buffer = new int[size];
            Recurse(0, 0);
            return result;

            void Recurse(int start, int depth)
            {
                if (depth == size)
                {
                    int[] combo = new int[size];
                    for (int i = 0; i < size; i++)
                    {
                        combo[i] = buffer[i];
                    }

                    result.Add(combo);
                    return;
                }

                for (int i = start; i <= source.Count - (size - depth); i++)
                {
                    buffer[depth] = source[i];
                    Recurse(i + 1, depth + 1);
                }
            }
        }
    }
}
