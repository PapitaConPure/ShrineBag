using ConfigEntryExt;
using ConfigEntryExt.Constraints;

namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		public enum QualityCompatStratType {
			BackToVanilla,
			UseSpecialBag,
		}
		public static readonly ConstrainedConfigEntry<QualityCompatStratType, ListEntryConstraint<QualityCompatStratType>> QualityCompatStrat = new(
			section: "Compatibility",
			name: "(Quality) Strategy",
			description: Paragraph(
				"Quality variants of Chance Doll cause Shrines of Chance to grant <style=cIsHealing>additional rewards</style>.",
				"In order for this behavior to work with this mod, shrines will try to <style=cIsUtility>relinquish control</style> of their outcomes to Quality Mod when they run out of bags and any player holds a quality Chance Doll.",
				"",
				"You can choose how the extra purchases granted by quality Chance Dolls are handled:",
				"* <style=cUserSetting>BackToVanilla</style>: use the <style=cIsUtility>vanilla behavior</style>. This means that shrines will return to being <style=cDeath>completely random</style> after bag purchases are exhausted.",
				"* <style=cUserSetting>UseSpecialBag</style>: create a <style=cIsUtility>special compatibility bag</style> that contains the <style=cIsHealing>exact rewards</style> granted by the item.",
				Note("If you see this setting, you have ItemQualities enabled and this matters for you!")),
			defaultValue: QualityCompatStratType.UseSpecialBag,
			constraint: new(typeof(QualityCompatStratType)));

		public enum QualityCompatSpecialBagFailureFillKey {
			None,
			Half,
			Third,
			Follow,
		}
		public static readonly ConstrainedConfigEntry<QualityCompatSpecialBagFailureFillKey, ListEntryConstraint<QualityCompatSpecialBagFailureFillKey>> QualityCompatBagFailureFillMode = new(
			section: "Compatibility",
			name: "(Quality) Bag Failure Fill Mode",
			description: Paragraph(
				"Determines how many <style=cDeath>failures</style> should be added to the <style=cIsUtility>special compatibility bag</style>, if chosen as the compatibility strategy. This doesn't affect the bag's <style=cIsHealing>reward</style> count.",
				"",
				"* <style=cUserSetting>None</style>: every outcome will be a <style=cIsHealing>reward</style>.",
				"* <style=cUserSetting>Half</style>: up to half the outcomes will be <style=cDeath>failures</style>.",
				"* <style=cUserSetting>Third</style>: up to a third of the outcomes will be <style=cDeath>failures</style>.",
				"* <style=cUserSetting>Follow</style>: follow the \"<style=cUserSetting>Max. Failures per Bag</style>\" setting, as normal bags do.",
				Note("If you see this setting, you have ItemQualities enabled and this matters for you!")),
			defaultValue: QualityCompatSpecialBagFailureFillKey.Half,
			constraint: new(typeof(QualityCompatSpecialBagFailureFillKey)));
	}
}
