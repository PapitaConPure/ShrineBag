using ConfigEntryExt;
using ConfigEntryExt.Constraints;

namespace ShrineBag.Settings {
	internal static partial class ModSettings {
		public static readonly ConstrainedConfigEntry<float, RangeEntryConstraint<float>> CreditsFactor = new(
			section: "Balancing",
			name: "Credit Cost Multiplier",
			description: Paragraph(
				"You can scale the <style=cIsUtility>spawn cost</style> of each shrine by a factor in relation to vanilla.",
				Note("This may help with balance but is usually better left untouched.")),
			defaultValue: 1f,
			constraint: new(Min: 0.1f, Max: 8f));

		public static readonly ConstrainedConfigEntry<float, RangeEntryConstraint<float>> WeightFactor = new(
			section: "Balancing",
			name: "Weight Multiplier",
			description: Paragraph(
				"You can scale the <style=cIsUtility>weight</style> (likelihood of being chosen over another interactable) of Shrines of Chance by a factor in relation to vanilla.",
				Note("This may help with balance but is usually better left untouched.")),
			defaultValue: 1f,
			constraint: new(Min: 0.1f, Max: 8f));
	}
}
