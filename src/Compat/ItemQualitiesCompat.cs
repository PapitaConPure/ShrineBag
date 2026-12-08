using ItemQualities;
using ItemQualities.Utilities.Extensions;
using RoR2;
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
		internal static bool HasQualityChanceDoll() {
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

		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static bool TryRefreshQualityChanceDollMaxPurchases(ShrineChanceBehavior self) {
			CacheReflection();

			ShrineChanceExtraStatsTracker shrineChanceExtraStatsTracker = self.GetComponent<ShrineChanceExtraStatsTracker>();
			if(shrineChanceExtraStatsTracker == null)
				return false;

			BaseMaxInteractionsField.SetValue(shrineChanceExtraStatsTracker, self.successfulPurchaseCount);
			RefreshMaxPurchasesMethod.Invoke(shrineChanceExtraStatsTracker, null);

			return true;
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
		};
	}
}
