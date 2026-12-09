using ConfigEntryExt;
using ShrineBag.Compat;
using ShrineBag.Modules;
using ShrineBag.Utils;
using System;
using System.Text.RegularExpressions;

namespace ShrineBag.Settings {
	internal class ModSettingsManager {
		private static readonly Regex descModifierRegex = new(@"</?style(?:=[^>]*)?>", RegexOptions.Compiled);

		internal static void Initialize() {
			DescriptionModifiers.Register(description => descModifierRegex.Replace(description, ""));
			DescriptionModifiers.Register(description => description.Replace("< ! > ", ""));

			ShrineBagPlugin plugin = ShrineBagPlugin.Instance;

			ModSettings.Enabled.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.RewardCount.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.FailureCount.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.BagGenMode.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.BagGenCount.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.OnlyTrimLastBag.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			ModSettings.CreditsFactor.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.WeightFactor.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			if(ItemQualitiesCompat.Installed) {
				ModSettings.QualityCompatStrat.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
				ModSettings.QualityCompatBagFailureFillMode.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			}

			ModSettings.CouncilEnabled.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.CouncilSize.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.GiveStartupItems.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			ShrineBagPlugin.ModEnabled         = ModSettings.Enabled.RegisterFor(plugin);
			ShrineChanceModule.RewardCount     = ModSettings.RewardCount.RegisterFor(plugin);
			ShrineChanceModule.FailureCount    = ModSettings.FailureCount.RegisterFor(plugin);
			ShrineChanceModule.BagGenMode      = ModSettings.BagGenMode.RegisterFor(plugin);
			ShrineChanceModule.BagGenCount     = ModSettings.BagGenCount.RegisterFor(plugin);
			ShrineChanceModule.OnlyTrimLastBag = ModSettings.OnlyTrimLastBag.RegisterFor(plugin);

			ShrineChanceModule.CreditsFactor = ModSettings.CreditsFactor.RegisterFor(plugin);
			ShrineChanceModule.WeightFactor  = ModSettings.WeightFactor.RegisterFor(plugin);

			if(ItemQualitiesCompat.Installed) {
				ShrineChanceModule.QualityCompatStrat = ModSettings.QualityCompatStrat.RegisterFor(plugin);
				ShrineChanceModule.QualityCompatBagFailureFillMode = ModSettings.QualityCompatBagFailureFillMode.RegisterFor(plugin);
			}

			TestingModule.CouncilEnabled   = ModSettings.CouncilEnabled.RegisterFor(plugin);
			TestingModule.CouncilSize      = ModSettings.CouncilSize.RegisterFor(plugin);
			TestingModule.GiveStartupItems = ModSettings.GiveStartupItems.RegisterFor(plugin);

			ShrineBagPlugin.Megumin = ModSettings.Megumin.RegisterFor(plugin);
		}

		internal static void Cleanup() {
			ModSettings.GiveStartupItems.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.CouncilSize.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.CouncilEnabled.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			if(ItemQualitiesCompat.Installed) {
				ModSettings.QualityCompatBagFailureFillMode.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
				ModSettings.QualityCompatStrat.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			}

			ModSettings.WeightFactor.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.CreditsFactor.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			ModSettings.OnlyTrimLastBag.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.BagGenCount.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.BagGenMode.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.FailureCount.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.RewardCount.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.Enabled.UnobserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			DescriptionModifiers.Clear();
		}

		internal static void ConfigEntryExt_SettingMigrated(
			object sender,
			SectionKeyPair previous,
			SectionKeyPair current) {
			Log.Info($"Migrated setting from '{previous}' to '{current}'.");
		}

		public static bool TryInitializeRiskOfOptions() {
			if(!RiskOfOptionsCompat.Installed)
				return false;

			Log.Debug("Risk Of Options is installed. Trying to initialize support...");

			try {
				RiskOfOptionsCompat.SetModDescription(
					"Configure finite, shuffled bag generation and balancing tweaks for Shrines of Chance!");
				RiskOfOptionsCompat.SetModIcon(ModIcon.Load());

				RiskOfOptionsCompat.AddCheckboxOption(ModSettings.Enabled);
				RiskOfOptionsCompat.AddSliderOption(ModSettings.RewardCount);
				RiskOfOptionsCompat.AddSliderOption(ModSettings.FailureCount);
				RiskOfOptionsCompat.AddChoiceOption(ModSettings.BagGenMode);
				RiskOfOptionsCompat.AddSliderOption(ModSettings.BagGenCount);
				RiskOfOptionsCompat.AddCheckboxOption(ModSettings.OnlyTrimLastBag);

				RiskOfOptionsCompat.AddSliderOption(ModSettings.CreditsFactor, new(FormatString: "x{0:0.00}", Step: 0.01f));
				RiskOfOptionsCompat.AddSliderOption(ModSettings.WeightFactor, new(FormatString: "x{0:0.00}", Step: 0.01f));

				if(ItemQualitiesCompat.Installed) {
					RiskOfOptionsCompat.AddChoiceOption(ModSettings.QualityCompatStrat);
					RiskOfOptionsCompat.AddChoiceOption(ModSettings.QualityCompatBagFailureFillMode);
				}

				RiskOfOptionsCompat.AddCheckboxOption(ModSettings.CouncilEnabled);
				RiskOfOptionsCompat.AddSliderOption(ModSettings.CouncilSize);
				RiskOfOptionsCompat.AddCheckboxOption(ModSettings.GiveStartupItems);

				RiskOfOptionsCompat.AddChoiceOption(ModSettings.Megumin);

				Log.Debug("Risk Of Options support initialized!");
				return true;
			} catch(Exception ex) {
				Log.Error(ex);
				Log.Warning($"Could not register Risk of Options settings.");
				return false;
			}
		}
	}
}
