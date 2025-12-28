using BepInEx;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Collections.Generic;

namespace ChestToVoidCradle
{
    [BepInDependency(DirectorAPI.PluginGUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class ChestReplacementPlugin : BaseUnityPlugin
    {
        public const string PluginGUID = "fr.viiper.chesttovoidcradle";
        public const string PluginName = "ChestToVoidCradle";
        public const string PluginVersion = "1.0.0";

        private InteractableSpawnCard voidCradleCard;
        private int originalVoidCradleCost;
        private HashSet<string> chestsToReplace;

        public void Awake()
        {
            // Charger la SpawnCard du VRAI void cradle
            voidCradleCard = Addressables.LoadAssetAsync<InteractableSpawnCard>(
                "RoR2/DLC1/VoidChest/iscVoidChest.asset").WaitForCompletion();

            if (voidCradleCard == null)
            {
                Logger.LogError("Impossible de charger la void cradle spawn card!");
                return;
            }

            // Sauvegarder le coût original pour pouvoir le restaurer
            originalVoidCradleCost = voidCradleCard.directorCreditCost;

            Logger.LogInfo($"Void cradle spawn card chargée: {voidCradleCard.name}");
            Logger.LogInfo($"Coût original du void cradle: {originalVoidCradleCost}");

            // Initialiser la liste des coffres à remplacer
            chestsToReplace = new HashSet<string>
            {
                "iscChest1",
                "iscChest2",
                "iscChest1Stealthed",
                "iscCategoryChestDamage",
                "iscCategoryChestHealing",
                "iscCategoryChestUtility",
                "iscLockbox",
                "iscEquipmentBarrel",
                "iscTripleShop",
                "iscTripleShopLarge",
                "iscTripleShopEquipment"
            };

            // Hook le DirectorCore pour intercepter les spawns
            On.RoR2.DirectorCore.TrySpawnObject += DirectorCore_TrySpawnObject;

            Logger.LogInfo("Mod ChestToVoidCradle chargé !");
        }

        private GameObject DirectorCore_TrySpawnObject(On.RoR2.DirectorCore.orig_TrySpawnObject orig,
            global::RoR2.DirectorCore self,
            global::RoR2.DirectorSpawnRequest directorSpawnRequest)
        {
            // Vérifier si la SpawnCard est un coffre
            if (directorSpawnRequest?.spawnCard != null)
            {
                string cardName = directorSpawnRequest.spawnCard.name;

                if (chestsToReplace.Contains(cardName))
                {
                    // Sauvegarder le coût original du coffre
                    int originalChestCost = directorSpawnRequest.spawnCard.directorCreditCost;

                    Logger.LogInfo($"Interception de {cardName} (coût: {originalChestCost}), remplacement par void cradle");

                    // Modifier temporairement le coût du void cradle pour qu'il corresponde au coffre
                    voidCradleCard.directorCreditCost = originalChestCost;

                    // Remplacer par le void cradle
                    directorSpawnRequest.spawnCard = voidCradleCard;
                }
            }

            // Appeler la méthode originale et retourner le résultat
            GameObject result = orig(self, directorSpawnRequest);

            // Restaurer le coût original du void cradle après le spawn
            voidCradleCard.directorCreditCost = originalVoidCradleCost;

            return result;
        }

        public void OnDestroy()
        {
            // Cleanup: retirer le hook et restaurer le coût original
            On.RoR2.DirectorCore.TrySpawnObject -= DirectorCore_TrySpawnObject;

            if (voidCradleCard != null)
            {
                voidCradleCard.directorCreditCost = originalVoidCradleCost;
            }
        }
    }
}
