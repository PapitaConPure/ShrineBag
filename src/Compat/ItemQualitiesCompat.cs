using ItemQualities;
using ItemQualities.Utilities.Extensions;
using RoR2;
using ShrineBag.Modules;
using ShrineBag.Settings;
using ShrineBag.Utils;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace ShrineBag.Compat {
	internal class ItemQualitiesCompat {
		public const string GUID = "com.Gorakh.ItemQualities";

		public static bool Installed => BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(GUID);

		private static FieldInfo BaseMaxInteractionsField = null;
		private static MethodInfo RefreshMaxPurchasesMethod = null;

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		public static bool HasQualityChanceDoll() {
			CacheReflection();

			ItemQualityGroup chanceDollQualityGroup = ItemQualitiesContent.ItemQualityGroups.ExtraShrineItem;

			foreach(PlayerCharacterMasterController playerMaster in PlayerCharacterMasterController.instances) {
				if(!playerMaster.isConnected)
					continue;

				Inventory masterInventory = playerMaster.master?.inventory;
				if(masterInventory == null)
					continue;

				ItemQualityCounts qualityChanceDollCount = masterInventory.GetItemCountsEffective(chanceDollQualityGroup);
				if(qualityChanceDollCount.TotalQualityCount > 0)
					return true;
			}

			return false;
		}

		public enum ShrineControlResult {
			Kept,
			GivenUp,
			Failed,
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		public static ShrineControlResult HandleDepletedShrine(ShrineChanceBehavior shrine, ShrineChanceBagMarket bagMarket, ref ShrineChanceBag bag) {
			return ShrineChanceModule.QualityCompatStrat.Value switch {
				ModSettings.QualityCompatStratType.BackToVanilla => TryGiveUpShrineToVanilla(shrine, bagMarket),
				ModSettings.QualityCompatStratType.UseSpecialBag => TryKeepShrineWithSpecialBag(bagMarket, ref bag),
				_ => ShrineControlResult.Failed,
			};
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static ShrineControlResult TryGiveUpShrineToVanilla(ShrineChanceBehavior shrine, ShrineChanceBagMarket bagMarket) {
			if(!TryRefreshQualityChanceDollMaxPurchases(shrine))
				return ShrineControlResult.Failed;

			bagMarket.Drop();
			return ShrineControlResult.GivenUp;
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static ShrineControlResult TryKeepShrineWithSpecialBag(ShrineChanceBagMarket bagMarket, ref ShrineChanceBag bag) {
			int extraRewards = GetQualityChanceDollExtraRewards();

			Log.Debug($"Extra rewards = {extraRewards}");

			if(extraRewards == 0)
				return ShrineControlResult.Failed;

			bagMarket.CreateSpecialBag(extraRewards);
			bag = bagMarket.CurrentBag;

			Log.Debug($"Bag capacity = {bag.Capacity}");

			return ShrineControlResult.Kept;
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static bool TryRefreshQualityChanceDollMaxPurchases(ShrineChanceBehavior shrine) {
			CacheReflection();

			ShrineChanceExtraStatsTracker shrineChanceExtraStatsTracker = shrine.GetComponent<ShrineChanceExtraStatsTracker>();
			if(shrineChanceExtraStatsTracker == null)
				return false;

			BaseMaxInteractionsField.SetValue(shrineChanceExtraStatsTracker, shrine.successfulPurchaseCount);
			RefreshMaxPurchasesMethod.Invoke(shrineChanceExtraStatsTracker, null);

			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static int GetQualityChanceDollExtraRewards() {
			ItemQualityCounts totalCounts = ItemQualityCounts.zero;

			foreach(PlayerCharacterMasterController playerMaster in PlayerCharacterMasterController.instances) {
				if(!playerMaster.isConnected)
					continue;

				Inventory masterInventory = playerMaster.master?.inventory;
				if(masterInventory == null)
					continue;

				totalCounts += masterInventory.GetItemCountsEffective(
					ItemQualitiesContent.ItemQualityGroups.ExtraShrineItem);
			}

			return
				1 * totalCounts.UncommonCount +
				2 * totalCounts.RareCount +
				3 * totalCounts.EpicCount +
				5 * totalCounts.LegendaryCount;
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private static void CacheReflection() {
			BaseMaxInteractionsField ??= typeof(ShrineChanceExtraStatsTracker).GetField("_baseMaxInteractions",
				BindingFlags.Instance | BindingFlags.NonPublic);

			RefreshMaxPurchasesMethod ??= typeof(ShrineChanceExtraStatsTracker).GetMethod("refreshMaxPurchases",
				BindingFlags.Instance | BindingFlags.NonPublic);
		}

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static IEnumerable<ItemDef> GetStartupItems() {
			for(QualityTier tier = 0; tier < QualityTier.Count; tier++)
				yield return ItemQualitiesContent.ItemQualityGroups.ExtraShrineItem.GetItemDef(tier);
		}
	}
}
