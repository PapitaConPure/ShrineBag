using BepInEx.Configuration;
using RoR2;
using ShrineBag.Compat;
using ShrineBag.Settings;
using ShrineBag.Testing;
using ShrineBag.Utils;
using System;
using System.Linq;
using UnityEngine.Networking;
using static ShrineBag.ShrineChanceBagMarket;

namespace ShrineBag.Modules {
	internal static class ShrineChanceModule {
		internal static ConfigEntry<int> RewardCount;
		internal static ConfigEntry<int> FailureCount;
		internal static ConfigEntry<BagGenModeKey> BagGenMode;
		internal static ConfigEntry<int> BagGenCount;
		internal static ConfigEntry<bool> OnlyTrimLastBag;

		internal static ConfigEntry<float> CreditsFactor;
		internal static ConfigEntry<float> WeightFactor;

		internal static ConfigEntry<ModSettings.QualityCompatStratType> QualityCompatStrat;
		internal static ConfigEntry<ModSettings.QualityCompatSpecialBagFailureFillKey> QualityCompatBagFailureFillMode;

		public static bool ModuleEnabled {
			get;
			set {
				if(field == value)
					return;

				if(field = value) {
					On.RoR2.ShrineChanceBehavior.AddShrineStack += ShrineChanceBehavior_AddShrineStack;
					On.RoR2.SceneDirector.PopulateScene += SceneDirector_PopulateScene;
					On.RoR2.SceneDirector.GenerateInteractableCardSelection += SceneDirector_GenerateInteractableCardSelection;
				} else {
					On.RoR2.SceneDirector.GenerateInteractableCardSelection -= SceneDirector_GenerateInteractableCardSelection;
					On.RoR2.SceneDirector.PopulateScene -= SceneDirector_PopulateScene;
					On.RoR2.ShrineChanceBehavior.AddShrineStack -= ShrineChanceBehavior_AddShrineStack;
				}
			}
		}

		public static void Initialize() {
			OnSettingChanged();

			ShrineBagPlugin.ModEnabled.SettingChanged += ConfigEntry_SettingChanged;
		}

		public static void Cleanup() {
			ShrineBagPlugin.ModEnabled.SettingChanged -= ConfigEntry_SettingChanged;
		}

		private static void ConfigEntry_SettingChanged(object sender, EventArgs e) => OnSettingChanged();

		private static void OnSettingChanged() {
			ModuleEnabled = ShrineBagPlugin.ModEnabled.Value;
		}

		private static void ShrineChanceBehavior_AddShrineStack(
			On.RoR2.ShrineChanceBehavior.orig_AddShrineStack origAddShrineStack,
			ShrineChanceBehavior self,
			Interactor activator) {
			if(!NetworkServer.active || self == null || !ModuleEnabled) {
				origAddShrineStack(self, activator);
				return;
			}

			ShrineChanceBagMarket bagMarket = self.GetComponent<ShrineChanceBagMarket>()
				?? self.gameObject.AddComponent<ShrineChanceBagMarket>();

			if(bagMarket.Dropped) {
				origAddShrineStack(self, activator);
				return;
			}

			if(!bagMarket.TryGetUnfinishedOrNextBag(out ShrineChanceBag bag) || !bag.TryDraw(out bool rewarded)) {
				if(!ItemQualitiesCompat.Installed || !ItemQualitiesCompat.HasQualityChanceDoll()) {
					panicDisableShrine();
					return;
				}

				switch(ItemQualitiesCompat.HandleDepletedShrine(self, bagMarket, ref bag)) {
				case ItemQualitiesCompat.ShrineControlResult.GivenUp:
					origAddShrineStack(self, activator);
					return;

				case ItemQualitiesCompat.ShrineControlResult.Kept:
					if(!bag.TryDraw(out rewarded)) {
						panicDisableShrine();
						return;
					}

					break;

				default:
					panicDisableShrine();
					return;
				}
			}

			float previousFailureChance = self.failureChance;
			self.failureChance = rewarded ? -1f : 1f;

			//Bag size and number of bags are not always deterministic, maxPurchaseCount must be dynamic
			if(rewarded) {
				//Offset by +1 because orig will increment successfulPurchaseCount before checking
				self.maxPurchaseCount = self.successfulPurchaseCount + (bagMarket.IsDepleted ? 1 : 2);

				if(ItemQualitiesCompat.Installed
				&& ItemQualitiesCompat.HasQualityChanceDoll()
				&& bagMarket.IsDepleted
				&& !bag.IsSpecial)
					self.maxPurchaseCount++;
			}


			try {
				origAddShrineStack(self, activator);
			} finally {
				self.failureChance = previousFailureChance;
			}

			void panicDisableShrine() {
				self.maxPurchaseCount = self.successfulPurchaseCount;
				PurchaseInteraction interaction = self.GetComponent<PurchaseInteraction>();
				interaction?.SetAvailable(false);
			}
		}

		private static WeightedSelection<DirectorCard> SceneDirector_GenerateInteractableCardSelection(
			On.RoR2.SceneDirector.orig_GenerateInteractableCardSelection origGenerateInteractableCardSelection,
			SceneDirector self) {
			WeightedSelection<DirectorCard> directorWeights = origGenerateInteractableCardSelection(self);

			if(!NetworkServer.active
			|| self == null
			|| directorWeights == null
			|| !ModuleEnabled
			|| WeightFactor.Value.AboutEquals(1f, 0.01f))
				return directorWeights;

			try {
				ShrineChanceSpawnCardManager spawnCardManager = self.GetComponent<ShrineChanceSpawnCardManager>()
					?? self.gameObject.AddComponent<ShrineChanceSpawnCardManager>();

				spawnCardManager.ApplyWeightFactor(directorWeights, WeightFactor.Value);
			} catch(Exception ex) {
				Log.Warning($"Couldn't apply Shrine of Chance Spawn Card weight factor: {ex}"
					+ $"\nGot WeightedSelection with {directorWeights.Count} Spawn Card choices:"
					+ $"\n{string.Join("\n", directorWeights.choices.Select(c => $"* {c.weight} =?> ${c.value.cost} / {c.value.spawnCard.name}"))}"
				);
			}

			return directorWeights;
		}

		private static void SceneDirector_PopulateScene(On.RoR2.SceneDirector.orig_PopulateScene origPopulateScene, SceneDirector self) {
			if(!NetworkServer.active || self == null) {
				origPopulateScene(self);
				return;
			}

			TheEvilCouncil.Prepare();

			try {
				ShrineChanceSpawnCardManager spawnCardManager = self.GetComponent<ShrineChanceSpawnCardManager>()
					?? self.gameObject.AddComponent<ShrineChanceSpawnCardManager>();

				if(ModuleEnabled && !CreditsFactor.Value.AboutEquals(1f, 0.01f))
					spawnCardManager.ApplyCreditCostFactor(CreditsFactor.Value);
				else if(spawnCardManager.Initialized)
					spawnCardManager.ResetCreditCost();
			} catch(Exception ex) {
				Log.Error($"Failed to set Shrine of Chance Spawn Card credit cost: {ex}");
			} finally {
				origPopulateScene(self);
			}
		}
	}
}
