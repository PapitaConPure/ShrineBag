using ConfigEntryExt;
using ConfigEntryExt.Constraints;
using static ShrineBag.ShrineChanceBagMarket;

namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		public static readonly ConfigEntryExt<bool> Enabled = new(
			section: "General",
			name: "Enabled",
			description: "Enables the mod.",
			defaultValue: true);

		public static readonly ConstrainedConfigEntry<int, RangeEntryConstraint<int>> RewardCount = new(
			section: "General",
			name: "Total Rewards per Bag",
			description: Paragraph(
				"Number of prayers that give a <style=cIsHealing>reward</style>, per bag.",
				"",
				"<style=cShrine>You offer to the shrine and are rewarded!</style>"),
			defaultValue: 2,
			constraint: new(Min: 1, Max: 20));

		public static readonly ConstrainedConfigEntry<int, RangeEntryConstraint<int>> FailureCount = new(
			section: "General",
			name: "Max. Failures per Bag",
			description: Paragraph(
				"Number of prayers that give <style=cDeath>nothing</style>, per bag.",
				"",
				"<style=cShrine>You offer to the shrine, but gain nothing.</style>"),
			defaultValue: 4,
			constraint: new(Min: 0, Max: 20));

		public static readonly ConstrainedConfigEntry<BagGenModeKey, ListEntryConstraint<BagGenModeKey>> BagGenMode = new(
			section: "General",
			name: "Bag Gen. Mode",
			description: Paragraph(
				"Determines how many bags of outcomes each shrine holds. Works together with \"<style=cUserSetting>Bag Gen. Count</style>\".",
				"When a bag is depleted, the shrine uses the next bag if one is available.",
				"",
				"Let <style=cIsUtility>N</style> be the configured \"<style=cUserSetting>Bag Gen. Count</style>\":",
				"* <style=cUserSetting>Exact</style>: each shrine holds exactly <style=cIsUtility>N</style> bags.",
				"* <style=cUserSetting>Random</style>: each shrine randomly holds 1 to <style=cIsUtility>N</style> bags.",
				"* <style=cUserSetting>Infinite</style>: every shrine holds <style=cIsUtility>infinite</style> bags!"),
			defaultValue: BagGenModeKey.Exact,
			constraint: new(typeof(BagGenModeKey)));

		public static readonly ConstrainedConfigEntry<int, RangeEntryConstraint<int>> BagGenCount = new(
			section: "General",
			name: "Bag Gen. Count",
			description: Paragraph(
				"Sets the number of bags used by \"<style=cUserSetting>Bag Gen. Mode</style>\".",
				"When a bag is depleted, the shrine uses the next bag if one is available.",
				"",
				"* <style=cUserSetting>Exact</style>: each shrine holds exactly <style=cIsUtility>this many</style> bags.",
				"* <style=cUserSetting>Random</style>: each shrine randomly holds up to <style=cIsUtility>this many</style> bags.",
				"* <style=cUserSetting>Infinite</style>: <style=cDeath>this value has no effect</style>."),
			defaultValue: 1,
			constraint: new(Min: 1, Max: 5));

		public static readonly ConfigEntryExt<bool> OnlyTrimLastBag = new(
			section: "General",
			name: "Only Trim Last Bag",
			description: Paragraph(
				"Bags can be <style=cIsUtility>trimmed</style> so that their last outcome is always a <style=cIsHealing>reward</style>.",
				"",
				"* When <style=cUserSetting>enabled</style>, only the final bag is <style=cIsUtility>trimmed</style>. This can result in wider gaps between rewards.",
				"* When <style=cUserSetting>disabled</style>, every bag is <style=cIsUtility>trimmed</style>. This makes in-between bags that would otherwise end with one or more failures smaller."),
			defaultValue: true);
	}
}
