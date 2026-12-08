using BepInEx.Configuration;
using RoR2;
using ShrineBag.Testing;
using ShrineBag.Utils;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace ShrineBag.Modules {
	internal static class TestingModule {
		internal static ConfigEntry<bool> CouncilEnabled;
		internal static ConfigEntry<int> CouncilSize;
		internal static ConfigEntry<bool> GiveStartupItems;

		public static bool ModuleEnabled {
			get;
			set {
				if(field == value)
					return;

				if(field = value) {
					On.RoR2.VehicleSeat.OnPassengerExit += VehicleSeat_OnPassengerExit;
				} else {
					On.RoR2.VehicleSeat.OnPassengerExit -= VehicleSeat_OnPassengerExit;
				}
			}
		}

		public static void Initialize() {
			OnSettingChanged();

			ShrineBagPlugin.Enabled.SettingChanged += Enabled_SettingChanged;
			CouncilEnabled.SettingChanged += Enabled_SettingChanged;
			GiveStartupItems.SettingChanged += Enabled_SettingChanged;
		}

		private static void Enabled_SettingChanged(object sender, EventArgs e) => OnSettingChanged();

		private static void OnSettingChanged() {
			ModuleEnabled = ShrineBagPlugin.Enabled.Value
				&& (CouncilEnabled.Value || GiveStartupItems.Value);
		}

		public static void Cleanup() {
			GiveStartupItems.SettingChanged -= Enabled_SettingChanged;
			CouncilEnabled.SettingChanged -= Enabled_SettingChanged;
			ShrineBagPlugin.Enabled.SettingChanged -= Enabled_SettingChanged;
		}

		private static void VehicleSeat_OnPassengerExit(
			On.RoR2.VehicleSeat.orig_OnPassengerExit origOnPassengerExit,
			VehicleSeat self,
			GameObject passenger) {
			origOnPassengerExit(self, passenger);

			if(!NetworkServer.active || self == null || passenger == null || !ModuleEnabled)
				return;

			CharacterBody passengerBody = self.currentPassengerBody ?? passenger.GetComponent<CharacterBody>();

			if(passengerBody == null || !passengerBody.isPlayerControlled)
				return;

			if(Run.instance == null || Run.instance.stageClearCount != 0)
				return;

			if(CouncilEnabled.Value)
				TrySpawnCouncil();

			if(GiveStartupItems.Value)
				StartupItems.GiveItems(passengerBody);
		}

		private static void TrySpawnCouncil() {
			try {
				if(TheEvilCouncil.AlreadySpawned)
					return;

				TheEvilCouncil.BeEvil(CouncilSize.Value);
			} catch(Exception ex) {
				Log.Error($"Failed to spawn {CouncilSize.Value} Shrines of Chance circle around player: {ex}");
			}
		}
	}
}
