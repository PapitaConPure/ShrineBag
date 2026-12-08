using ConfigEntryExt;
using ConfigEntryExt.Constraints;

namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		public enum QualityCompatStratType {
			DefaultToVanilla,
			GenerateSpecialBag,
		}
		public static readonly ConstrainedConfigEntry<QualityCompatStratType, ListEntryConstraint<QualityCompatStratType>> ItemQualityCompatStrat = new(
			section: "Compatibility",
			name: "(Quality) Strategy",
			description: Paragraph(
				"Quality variants of Chance Doll cause Shrines of Chance grant <style=cIsHealing>additional rewards</style>.",
				"In order for this behavior to work with this mod, shrines will try to <style=cIsUtility>relinquish control</style> of their <style=cShrine>outcomes</style> to Quality Mod when they run out of bags and any player holds a quality Chance Doll.",
				"",
				"You can choose how the <style=cIsHealing>additional rewards</style> granted by quality Chance Dolls are handled:",
				"* <style=cUserSetting>DefaultToVanilla</style>: use the <style=cIsUtility>vanilla behavior</style>. This means that shrines will return to being <style=cDeath>completely random</style> after <style=cIsHealing>bag-sourced rewards</style> are exhausted.",
				"* <style=cUserSetting>GenerateSpecialBag</style>: generate a <style=cIsUtility>special compatibility bag</style> that contains the exact <style=cIsHealing>rewards</style> granted by the item.",
				Note("If you see this setting, you have ItemQualities enabled and this matters for you!")),
			defaultValue: QualityCompatStratType.GenerateSpecialBag,
			constraint: new(typeof(QualityCompatStratType)));

		public enum QualityCompatSpecialBagFailureFillKey {
			Half,
			Third,
			Follow,
		}
		public static readonly ConstrainedConfigEntry<QualityCompatSpecialBagFailureFillKey, ListEntryConstraint<QualityCompatSpecialBagFailureFillKey>> ItemQualityCompatSpecialBagFailureFillMode = new(
			section: "Compatibility",
			name: "(Quality) Failure Fill Mode",
			description: Paragraph(
				"Determines how many <style=cDeath>failures</style> should be added to the <style=cIsUtility>special compatibility bag</style>, if chosen as the compatibility strategy. This doesn't affect the bag's <style=cIsHealing>reward</style> count.",
				"",
				"* <style=cUserSetting>Half</style>: up to half the <style=cShrine>outcomes</style> will be <style=cDeath>failures</style>.",
				"* <style=cUserSetting>Third</style>: up to a third of the <style=cShrine>outcomes</style> will be <style=cDeath>failures</style>.",
				"* <style=cUserSetting>Follow</style>: follow the \"<style=cUserSetting>Max. Failures per Bag</style>\" setting, as normal bags do.",
				Note("If you see this setting, you have ItemQualities enabled and this matters for you!")),
			defaultValue: QualityCompatSpecialBagFailureFillKey.Half,
			constraint: new(typeof(QualityCompatSpecialBagFailureFillKey)));
	}
}
