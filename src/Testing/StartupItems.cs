using RoR2;
using ShrineBag.Compat;

namespace ShrineBag.Testing {
	internal static class StartupItems {
		private static readonly ItemDef[] Items = [
			DLC2Content.Items.ExtraShrineItem,
			..ItemQualitiesCompat.Installed ? ItemQualitiesCompat.GetStartupItems() : [],
		];

		public static void GiveItems(CharacterBody body) {
			if(body == null || body.inventory == null)
				return;

			foreach(ItemDef item in Items)
				body.inventory.GiveItemPermanent(item);
		}

		public static void StealItems(CharacterBody body) {
			if(body == null || body.inventory == null)
				return;

			foreach(ItemDef item in Items)
				if(body.inventory.GetItemCountPermanent(item) > 0)
					body.inventory.RemoveItemPermanent(item);
		}
	}
}
