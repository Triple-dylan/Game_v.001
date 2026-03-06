using System.Collections.Generic;
using UnityEngine;

namespace BlackLedger.Data
{
    [CreateAssetMenu(menuName = "Black Ledger/Config/Game Config", fileName = "GameConfig")]
    public sealed class GameConfigSO : ScriptableObject
    {
        [Header("Alignment")]
        [Range(-100, 100)]
        public int minAlignment = -100;

        [Range(-100, 100)]
        public int maxAlignment = 100;

        [Range(-100, 100)]
        public int radiantThreshold = 40;

        [Range(-100, 100)]
        public int profaneThreshold = -40;

        [Header("Hub Movement")]
        public float moveSpeed = 5.5f;
        public float acceleration = 20f;
        public float deceleration = 24f;

        [Header("Interaction")]
        public float interactionRadius = 2.2f;

        [Header("Combat")]
        public int startingHandSize = 9;
        public int normalCardsPerPlay = 5;
        public int drawPerTurn = 1;
        public int aceBonusDraw = 1;
        public bool allowInCombatReshuffle;
        public bool fatigueStartsOnEmptyDrawPile = true;
        public int maxMulliganSwapCount = 4;
        public int playerMaxHealth = 100;
        public int enemyMaxHealth = 100;
        public int enemyCounterDamage = 12;
        public int runChainEncounterCount = 3;
        public bool usePokerCombatLoop = true;

        [Header("Poker Hand Base Damage")]
        public int highCardDamage = 2;
        public int pairDamage = 5;
        public int twoPairDamage = 8;
        public int threeOfAKindDamage = 10;
        public int straightDamage = 12;
        public int flushDamage = 15;
        public int fullHouseDamage = 20;
        public int fourOfAKindDamage = 25;
        public int straightFlushDamage = 30;

        [Header("Poker Rank Scaling")]
        public int rankScalingStart = 5;
        public int rankScalingPerRank = 1;

        [Header("Suit Flavor (Optional)")]
        public bool enableSuitFlavorBonuses;
        public int heartsHealBonus = 2;
        public float spadesCritChanceBonus = 10f;
        public int diamondsEnergyBonus = 1;
        public int clubsShieldBonus = 1;

        [Header("Hand Layout")]
        public float handArcDegrees = 36f;
        public float handSpacing = 140f;
        public float hoverLift = 40f;
        public float hoverScale = 1.12f;
        public float hoverAnimSeconds = 0.08f;
        public float playAnimSeconds = 0.18f;
        public float discardAnimSeconds = 0.14f;

        [Header("Visual Feedback")]
        public float enemyHitFlashSeconds = 0.12f;
        public float cameraShakeAmplitude = 0.35f;
        public float cameraShakeDuration = 0.12f;

        [Header("Run Content")]
        public List<CardDefinitionSO> skillCardPool = new();
        public List<TotemDefinitionSO> totemPool = new();
        public List<EnemyArchetypeProfileSO> enemyArchetypes = new();
        public List<ThemeProfileSO> themeProfiles = new();

        public int GetBaseDamage(PokerHandType handType)
        {
            return handType switch
            {
                PokerHandType.HighCard => highCardDamage,
                PokerHandType.Pair => pairDamage,
                PokerHandType.TwoPair => twoPairDamage,
                PokerHandType.ThreeOfAKind => threeOfAKindDamage,
                PokerHandType.Straight => straightDamage,
                PokerHandType.Flush => flushDamage,
                PokerHandType.FullHouse => fullHouseDamage,
                PokerHandType.FourOfAKind => fourOfAKindDamage,
                PokerHandType.StraightFlush => straightFlushDamage,
                _ => highCardDamage,
            };
        }
    }
}
