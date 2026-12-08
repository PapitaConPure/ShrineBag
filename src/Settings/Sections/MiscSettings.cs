using ConfigEntryExt;

namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		public enum Megu {
			Megumin,
		};
		public static readonly ConfigEntryExt<Megu> Megumin = new(
			section: "Megumin",
			name: "Megumin",
			description: "<style=cDeath>Megumin</style>",
			defaultValue: Megu.Megumin);
	}
}
