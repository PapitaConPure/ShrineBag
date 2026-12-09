using ConfigEntryExt;
using ConfigEntryExt.Constraints;

namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		public static readonly ConfigEntryExt<bool> CouncilEnabled = new(
			section: "Testing",
			name: "Spawn The Council",
			description: "Spawns \"<style=cDeath>The Council</style>\" on stage 1 for testing purposes.",
			defaultValue: false);

		public static readonly ConstrainedConfigEntry<int, RangeEntryConstraint<int>> CouncilSize = new(
			section: "Testing",
			name: "Council Size",
			description: "Number of members that constitute \"<style=cDeath>The Council</style>\".",
			defaultValue: 5,
			constraint: new(Min: 3, Max: 12));

		public static readonly ConfigEntryExt<bool> GiveStartupItems = new(
			section: "Testing",
			name: "Give Startup Items",
			description: "Gives some shrine-related items to players on stage 1.",
			defaultValue: false);
	}
}
