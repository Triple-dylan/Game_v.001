using System;
using System.IO;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Systems
{
    public sealed class SaveService
    {
        public const int CurrentVersion = 1;
        private readonly string savePath;

        public SaveService(string filename = "black_ledger_save.json")
        {
            savePath = Path.Combine(Application.persistentDataPath, filename);
        }

        public string SavePath => savePath;

        public SaveDataV1 LoadOrCreate()
        {
            if (!File.Exists(savePath))
            {
                SaveDataV1 created = CreateDefault();
                SaveNow(created);
                return created;
            }

            try
            {
                string json = File.ReadAllText(savePath);
                SaveDataV1 upgraded = DeserializeAndUpgrade(json);
                SaveNow(upgraded);
                return upgraded;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Save load failed. Creating new save. Error: {ex.Message}");
                SaveDataV1 created = CreateDefault();
                SaveNow(created);
                return created;
            }
        }

        public void SaveNow(SaveDataV1 data)
        {
            if (data == null)
            {
                return;
            }

            data.saveVersion = CurrentVersion;
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);
        }

        public SaveDataV1 DeserializeAndUpgrade(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return CreateDefault();
            }

            SaveDataV1 parsed = JsonUtility.FromJson<SaveDataV1>(json);
            if (parsed == null)
            {
                return CreateDefault();
            }

            return UpgradeToLatest(parsed);
        }

        public SaveDataV1 UpgradeToLatest(SaveDataV1 source)
        {
            if (source == null)
            {
                return CreateDefault();
            }

            if (source.flags == null)
            {
                source.flags = new System.Collections.Generic.List<string>();
            }

            if (source.inventory == null)
            {
                source.inventory = new System.Collections.Generic.List<InventoryItemSaveData>();
            }

            if (source.npcStates == null)
            {
                source.npcStates = new System.Collections.Generic.List<NpcStateSaveData>();
            }

            source.characterSelection ??= new CharacterSelectionData();
            source.runState ??= new RunStateSaveData();
            source.runState.playerDrawPile ??= new System.Collections.Generic.List<string>();
            source.runState.playerHand ??= new System.Collections.Generic.List<string>();
            source.runState.playerDiscardPile ??= new System.Collections.Generic.List<string>();
            source.saveVersion = CurrentVersion;
            return source;
        }

        public SaveDataV1 CreateDefault()
        {
            return new SaveDataV1
            {
                saveVersion = CurrentVersion,
                alignment = 0,
                characterSelection = new CharacterSelectionData
                {
                    bodyType = BodyType.A,
                    hairIndex = 0,
                    skinToneIndex = 0,
                },
                runState = new RunStateSaveData(),
            };
        }
    }
}
