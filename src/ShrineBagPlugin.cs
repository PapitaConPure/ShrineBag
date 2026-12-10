using BepInEx;
using BepInEx.Configuration;
using R2API.Utils;
using ShrineBag.Settings;
using ShrineBag.Utils;
using ShrineBag.Compat;
using ShrineBag.Modules;

namespace ShrineBag {
	[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
	[NetworkCompatibility(CompatibilityLevel.NoNeedForSync, VersionStrictness.DifferentModVersionsAreOk)]
	[BepInDependency("com.papitaconpure.bepinextypedconfig", BepInDependency.DependencyFlags.HardDependency)]
	[BepInDependency(RiskOfOptionsCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
	[BepInDependency(ItemQualitiesCompat.GUID, BepInDependency.DependencyFlags.SoftDependency)]
	public sealed class ShrineBagPlugin: BaseUnityPlugin {
		internal static ConfigEntry<bool> ModEnabled;
		internal static ConfigEntry<ModSettings.Megu> Megumin;

		private static ShrineBagPlugin instance;
		public static ShrineBagPlugin Instance => instance;

		public void Awake() {
			SingletonHelper.Assign(ref instance, this);

			Log.Initialize(this.Logger);
			Log.MeasureActionIfDebug("Initialize Settings", ModSettingsManager.Initialize);
			Log.MeasureActionIfDebug("Initialize Main Module", ShrineChanceModule.Initialize);
			Log.MeasureActionIfDebug("Initialize Testing Module", TestingModule.Initialize);

			ModSettingsManager.TryInitializeRiskOfOptions();

			Log.Debug($"{PluginInfo.PLUGIN_NAME} {PluginInfo.PLUGIN_VERSION} loaded.");
		}

		public void OnDestroy() {
			Log.MeasureActionIfDebug("Cleanup Testing Module", TestingModule.Cleanup);
			Log.MeasureActionIfDebug("Cleanup Main Module", ShrineChanceModule.Cleanup);
			Log.MeasureActionIfDebug("Cleanup Settings", ModSettingsManager.Cleanup);

			Log.Debug($"{PluginInfo.PLUGIN_NAME} {PluginInfo.PLUGIN_VERSION} cleaned up.");

			SingletonHelper.Unassign(ref instance, this);
		}
	}
}
