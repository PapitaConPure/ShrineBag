using BepInEx;
using BepInEx.Configuration;
using R2API.Utils;
using RoR2;
using ShrineBag.Settings;
using ShrineBag.Testing;
using ShrineBag.Utils;
using System;
using UnityEngine;
using UnityEngine.Networking;
using static ShrineBag.ShrineChanceBagMarket;
using ConfigEntryExt;
using ShrineBag.Compat;

#if DEBUG
using System.Linq;
#endif

namespace ShrineBag {
	[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
	[NetworkCompatibility(CompatibilityLevel.NoNeedForSync, VersionStrictness.DifferentModVersionsAreOk)]
	[BepInDependency("com.rune580.riskofoptions", BepInDependency.DependencyFlags.SoftDependency)]
	[BepInDependency(ItemQualitiesCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
	public sealed class Plugin: BaseUnityPlugin {
		internal static ConfigEntry<bool> Enabled;
		internal static ConfigEntry<int> RewardCount;
		internal static ConfigEntry<int> FailureCount;
		internal static ConfigEntry<BagGenModeKey> BagGenMode;
		internal static ConfigEntry<int> BagGenCount;
		internal static ConfigEntry<bool> OnlyTrimLast;

		internal static ConfigEntry<float> CreditsFactor;
		internal static ConfigEntry<float> WeightFactor;

		internal static ConfigEntry<bool> CouncilEnabled;
		internal static ConfigEntry<int> CouncilSize;
		internal static ConfigEntry<bool> GiveStartupItems;

		internal static ConfigEntry<bool> Megumin;

		public void Awake() {
			Log.MeasureActionIfDebug("Register Settings", this.RegisterSettings);
			this.TryRegisterRiskOfOptions();

			On.RoR2.ShrineChanceBehavior.AddShrineStack += this.ShrineChanceBehavior_AddShrineStack;
			On.RoR2.SceneDirector.PopulateScene += this.SceneDirector_PopulateScene;
			On.RoR2.SceneDirector.GenerateInteractableCardSelection += this.SceneDirector_GenerateInteractableCardSelection;
			On.RoR2.VehicleSeat.OnPassengerExit += this.VehicleSeat_OnPassengerExit;

			Log.Debug($"{PluginInfo.PLUGIN_NAME} {PluginInfo.PLUGIN_VERSION} loaded.");
		}

		public void OnDestroy() {
			On.RoR2.VehicleSeat.OnPassengerExit -= this.VehicleSeat_OnPassengerExit;
			On.RoR2.SceneDirector.GenerateInteractableCardSelection -= this.SceneDirector_GenerateInteractableCardSelection;
			On.RoR2.SceneDirector.PopulateScene -= this.SceneDirector_PopulateScene;
			On.RoR2.ShrineChanceBehavior.AddShrineStack -= this.ShrineChanceBehavior_AddShrineStack;

			DescriptionModifiers.Clear();
		}

		private void ShrineChanceBehavior_AddShrineStack(
			On.RoR2.ShrineChanceBehavior.orig_AddShrineStack origAddShrineStack,
			ShrineChanceBehavior self,
			Interactor activator) {
			if(!NetworkServer.active || self == null || !Enabled.Value) {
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
				if(ItemQualitiesCompat.Installed
				&& ItemQualitiesCompat.HasQualityChanceDoll()
				&& ItemQualitiesCompat.TryRefreshQualityChanceDollMaxPurchases(self)) {
					bagMarket.Drop();
					origAddShrineStack(self, activator);
					return;
				}

				self.maxPurchaseCount = self.successfulPurchaseCount;

				PurchaseInteraction interaction = self.GetComponent<PurchaseInteraction>();
				interaction?.SetAvailable(false);

				return;
			}

			float previousFailureChance = self.failureChance;
			self.failureChance = rewarded ? -1f : 1f;

			//Bag size and number of bags are not always deterministic, maxPurchaseCount must be dynamic
			if(rewarded)
				//Offset by +1 because orig will increment successfulPurchaseCount before checking
				self.maxPurchaseCount = self.successfulPurchaseCount + (bagMarket.IsDepleted ? 1 : 2);

			try {
				origAddShrineStack(self, activator);
			} finally {
				self.failureChance = previousFailureChance;
			}
		}

		private WeightedSelection<DirectorCard> SceneDirector_GenerateInteractableCardSelection(
			On.RoR2.SceneDirector.orig_GenerateInteractableCardSelection origGenerateInteractableCardSelection,
			SceneDirector self) {
			WeightedSelection<DirectorCard> directorWeights = origGenerateInteractableCardSelection(self);

			if(!NetworkServer.active || self == null || directorWeights == null || !Enabled.Value || WeightFactor.Value.AboutEquals(1f, 0.01f))
				return directorWeights;

			try {
				ShrineChanceSpawnCardManager spawnCardManager = self.GetComponent<ShrineChanceSpawnCardManager>()
					?? self.gameObject.AddComponent<ShrineChanceSpawnCardManager>();

				spawnCardManager.ApplyWeightFactor(directorWeights, WeightFactor.Value);
			} catch(Exception ex) {
				this.Logger.LogWarning($"Couldn't apply Shrine of Chance Spawn Card weight factor: {ex}"
#if DEBUG
					+ $"\nGot WeightedSelection with {directorWeights.Count} Spawn Card choices:"
					+ $"\n{string.Join("\n", directorWeights.choices.Select(c => $"* {c.weight} =?> ${c.value.cost} / {c.value.spawnCard.name}"))}"
#endif
				);
			}

			return directorWeights;
		}

		private void SceneDirector_PopulateScene(On.RoR2.SceneDirector.orig_PopulateScene origPopulateScene, SceneDirector self) {
			if(!NetworkServer.active || self == null) {
				origPopulateScene(self);
				return;
			}

			TheEvilCouncil.Prepare();

			try {
				ShrineChanceSpawnCardManager spawnCardManager = self.GetComponent<ShrineChanceSpawnCardManager>()
					?? self.gameObject.AddComponent<ShrineChanceSpawnCardManager>();

				if(Enabled.Value && !CreditsFactor.Value.AboutEquals(1f, 0.01f))
					spawnCardManager.ApplyCreditCostFactor(CreditsFactor.Value);
				else if(spawnCardManager.Initialized)
					spawnCardManager.ResetCreditCost();
			} catch(Exception ex) {
				this.Logger.LogError($"Failed to set Shrine of Chance Spawn Card credit cost: {ex}");
			} finally {
				origPopulateScene(self);
			}
		}

		private void VehicleSeat_OnPassengerExit(On.RoR2.VehicleSeat.orig_OnPassengerExit origOnPassengerExit, VehicleSeat self, GameObject passenger) {
			origOnPassengerExit(self, passenger);

			if(!NetworkServer.active || self == null || passenger == null || !Enabled.Value)
				return;

			CharacterBody passengerBody = self.currentPassengerBody ?? passenger.GetComponent<CharacterBody>();

			if(passengerBody == null || !passengerBody.isPlayerControlled)
				return;

			if(Run.instance == null || Run.instance.stageClearCount != 0)
				return;

			if(CouncilEnabled.Value)
				this.TrySpawnCouncil();

			if(GiveStartupItems.Value)
				StartupItems.GiveItems(passengerBody);
		}

		private void TrySpawnCouncil() {
			try {
				if(TheEvilCouncil.AlreadySpawned)
					return;

				TheEvilCouncil.BeEvil(CouncilSize.Value);
			} catch(Exception ex) {
				this.Logger.LogError($"Failed to spawn {CouncilSize.Value} Shrines of Chance circle around player: {ex}");
			}
		}

		private void RegisterSettings() {
			DescriptionModifiers.Register(d => d.Replace("<style=cShrine>", ""));
			DescriptionModifiers.Register(d => d.Replace("</style>", ""));

			Enabled      = ModSettings.Enabled.RegisterFor(this);
			RewardCount  = ModSettings.RewardCount.RegisterFor(this);
			FailureCount = ModSettings.FailureCount.RegisterFor(this);
			BagGenMode   = ModSettings.BagGenMode.RegisterFor(this);
			BagGenCount  = ModSettings.BagGenCount.RegisterFor(this);
			OnlyTrimLast = ModSettings.OnlyTrimLastBag.RegisterFor(this);

			CreditsFactor = ModSettings.CreditsFactor.RegisterFor(this);
			WeightFactor  = ModSettings.WeightFactor.RegisterFor(this);

			CouncilEnabled   = ModSettings.CouncilEnabled.RegisterFor(this);
			CouncilSize      = ModSettings.CouncilSize.RegisterFor(this);
			GiveStartupItems = ModSettings.GiveStartupItems.RegisterFor(this);

			Megumin = ModSettings.Megumin.RegisterFor(this);
		}

		private void TryRegisterRiskOfOptions() {
			if(!RiskOfOptionsCompatManager.Enabled)
				return;

			try {
				RiskOfOptionsCompatManager.SetModDescription(
					"Configure finite, shuffled bag generation for Shrines of Chance!");
				RiskOfOptionsCompatManager.SetModIcon(ModIcon.Load());

				RiskOfOptionsCompatManager.AddCheckboxOption(Enabled);
				RiskOfOptionsCompatManager.AddSliderOption(RewardCount);
				RiskOfOptionsCompatManager.AddSliderOption(FailureCount);
				RiskOfOptionsCompatManager.AddChoiceOption(BagGenMode);
				RiskOfOptionsCompatManager.AddSliderOption(BagGenCount);
				RiskOfOptionsCompatManager.AddCheckboxOption(OnlyTrimLast);

				RiskOfOptionsCompatManager.AddSliderOption(CreditsFactor, new(FormatString: "x{0:0.00}", Step: 0.01f));
				RiskOfOptionsCompatManager.AddSliderOption(WeightFactor, new(FormatString: "x{0:0.00}", Step: 0.01f));

				RiskOfOptionsCompatManager.AddCheckboxOption(CouncilEnabled);
				RiskOfOptionsCompatManager.AddSliderOption(CouncilSize);
				RiskOfOptionsCompatManager.AddCheckboxOption(GiveStartupItems);

				RiskOfOptionsCompatManager.AddCheckboxOption(Megumin);
			} catch(Exception exception) {
				this.Logger.LogWarning($"Could not register Risk of Options settings: {exception}");
			}
		}
	}
}
