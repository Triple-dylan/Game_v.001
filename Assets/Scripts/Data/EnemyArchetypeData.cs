using System.Collections.Generic;
using UnityEngine;

namespace BlackLedger.Data
{
    public enum EnemyArchetypeType
    {
        PenitentWarden = 0,
        ProfaneDuelist = 1,
        CovenantSeer = 2,
        CathedralInquisitorBoss = 3,
    }

    [CreateAssetMenu(menuName = "Black Ledger/Combat/Enemy Archetype", fileName = "EnemyArchetype_")]
    public sealed class EnemyArchetypeProfileSO : ScriptableObject
    {
        [SerializeField] private EnemyArchetypeType archetypeType;
        [SerializeField] private string displayName = "Enemy";
        [TextArea]
        [SerializeField] private string description = "Enemy deck profile.";
        [SerializeField] private List<CardDefinitionSO> skillCards = new();
        [SerializeField] private float aggressionWeight = 1f;
        [SerializeField] private float sustainWeight = 1f;
        [SerializeField] private float controlWeight = 1f;
        [SerializeField] private bool hasPhaseTwo;
        [Range(0.1f, 0.9f)]
        [SerializeField] private float phaseTwoHealthThresholdNormalized = 0.5f;
        [SerializeField] private float phaseTwoAggressionMultiplier = 1.35f;
        [SerializeField] private float phaseTwoSustainMultiplier = 1.1f;
        [SerializeField] private float phaseTwoControlMultiplier = 1.25f;
        [SerializeField] private int phaseTwoDrawBonus = 1;
        [SerializeField] private int phaseTwoFlatDamageBonus = 4;

        public EnemyArchetypeType ArchetypeType => archetypeType;
        public string DisplayName => displayName;
        public string Description => description;
        public IReadOnlyList<CardDefinitionSO> SkillCards => skillCards;
        public float AggressionWeight => aggressionWeight;
        public float SustainWeight => sustainWeight;
        public float ControlWeight => controlWeight;
        public bool HasPhaseTwo => hasPhaseTwo;
        public float PhaseTwoHealthThresholdNormalized => phaseTwoHealthThresholdNormalized;
        public float PhaseTwoAggressionMultiplier => phaseTwoAggressionMultiplier;
        public float PhaseTwoSustainMultiplier => phaseTwoSustainMultiplier;
        public float PhaseTwoControlMultiplier => phaseTwoControlMultiplier;
        public int PhaseTwoDrawBonus => phaseTwoDrawBonus;
        public int PhaseTwoFlatDamageBonus => phaseTwoFlatDamageBonus;
    }
}
