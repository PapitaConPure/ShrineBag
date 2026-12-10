using ShrineBag.Modules;
using ShrineBag.Settings;
using ShrineBag.Utils;
using System;
using UnityEngine;

namespace ShrineBag {
	/// <summary>
	/// Represents a manager of bags of outcomes for Shrines of Chance.
	/// </summary>
	internal sealed class ShrineChanceBagMarket: MonoBehaviour {
		private ShrineChanceBag currentBag;
		private int usedBags;
		private int totalBags;
		private bool infinite;
		private bool onlyTrimLastBag;
		private bool initialized;
		private bool dropped;
		private System.Random rng;

		public enum BagGenModeKey {
			Exact,
			Random,
			Infinite,
		}

		/// <summary>
		/// Whether the market ran out of usable bags (<see langword="true"/>) or not (<see langword="false"/>).
		/// </summary>
		public bool IsDepleted => this.initialized && !this.infinite && this.currentBag.IsDepleted && this.usedBags >= this.totalBags;

		/// <summary>
		/// Whether the market was dropped in-game in favor of another implementation.
		/// (<see langword="true"/>) or not (<see langword="false"/>).
		/// </summary>
		public bool Dropped => this.dropped;

		/// <summary>
		/// The current bag being used by this market.
		/// </summary>
		public ShrineChanceBag CurrentBag => this.currentBag;

		/// <summary>
		/// Initializes the bag market based on the bags' configured rewards and failures and the market's configured generation settings.
		/// </summary>
		/// <param name="configuredBagRewardCount">The configured reward count for each bag.</param>
		/// <param name="configuredBagFailureCount">The configured failure count for each bag.</param>
		/// <param name="configuredBagGenMode">The configured bag generation mode.</param>
		/// <param name="configuredBagGenCount">The configured bag generation count, for when the mode is set to <see cref="BagGenModeKey.Exact"/> or <see cref="BagGenModeKey.Random"/>.</param>
		/// <remarks>Creates the first bag under <see cref="currentBag"/>.</remarks>
		private void Initialize(
			int configuredBagRewardCount,
			int configuredBagFailureCount,
			BagGenModeKey configuredBagGenMode,
			int configuredBagGenCount,
			bool onlyTrimLastBag) {
			BagGenModeKey bagGenMode = ModSettings.BagGenMode.Constraint.Clamp(configuredBagGenMode);
			int bagGenCount = ModSettings.BagGenCount.Constraint.Clamp(configuredBagGenCount);

			int sakuna = 397;
			this.rng = new(unchecked(Environment.TickCount * sakuna ^ this.GetInstanceID()));

			this.usedBags = 0;
			this.totalBags = bagGenMode switch {
				BagGenModeKey.Exact => bagGenCount,
				BagGenModeKey.Random => this.rng.Next(1, bagGenCount + 1),
				_ => -1,
			};
			this.onlyTrimLastBag = onlyTrimLastBag;
			this.infinite = bagGenMode == BagGenModeKey.Infinite;

			this.TryCreateBag(configuredBagRewardCount, configuredBagFailureCount);

			this.initialized = true;
		}

		/// <summary>
		/// Obtains the current bag if it's not depleted, or tries to create a new bag otherwise.
		/// </summary>
		/// <param name="bag">The obtained bag.</param>
		/// <returns>Whether a usable bag could be obtained (<see langword="true"/>) or not (<see langword="false"/>).</returns>
		public bool TryGetUnfinishedOrNextBag(out ShrineChanceBag bag) {
			int configuredBagRewardCount = ShrineChanceModule.RewardCount.Value;
			int configuredBagFailureCount = ShrineChanceModule.FailureCount.Value;
			BagGenModeKey bagGenMode = ShrineChanceModule.BagGenMode.Value;
			int bagGenCount = ShrineChanceModule.BagGenCount.Value;
			bool onlyTrimLastBag = ShrineChanceModule.OnlyTrimLastBag.Value;

			if(!this.initialized)
				this.Initialize(configuredBagRewardCount, configuredBagFailureCount, bagGenMode, bagGenCount, onlyTrimLastBag);

			if(this.currentBag.IsDepleted && !this.TryCreateBag(configuredBagRewardCount, configuredBagFailureCount)) {
				bag = null;
				return false;
			}

			bag = this.currentBag;
			return true;
		}

		/// <summary>
		/// Drops this bag market in-game in favor of another implementation.
		/// </summary>
		/// <remarks>Should only be done once.</remarks>
		public void Drop() {
			if(this.dropped) {
				Log.Error("Shrine of Chance Bag Market was already dropped before. This is probably an issue caused by another mod!");
				return;
			}

			this.dropped = true;
			this.initialized = false;
			this.currentBag = null;
			this.rng = null;
		}

		public void CreateSpecialBag(int rewardCount) {
			int failureCount = this.GetSpecialBagFailureCount(rewardCount);

			this.usedBags++;
			this.totalBags++;
			this.currentBag = new(
				rewardCount,
				failureCount,
				config: new(
					RNG: this.rng,
					Trim: true,
					NoClamp: true)) {
				IsSpecial = true,
			};
		}

		private int GetSpecialBagFailureCount(int rewardCount) {
			return ShrineChanceModule.QualityCompatBagFailureFillMode.Value switch {
				ModSettings.QualityCompatSpecialBagFailureFillKey.None => 0,
				ModSettings.QualityCompatSpecialBagFailureFillKey.Half => rewardCount,
				ModSettings.QualityCompatSpecialBagFailureFillKey.Third => rewardCount / 2,
				_ => ModSettings.FailureCount.Constraint.Clamp(ShrineChanceModule.FailureCount.Value),
			};
		}

		/// <summary>
		/// Tries to create a new bag based on the configured bag generation settings.
		/// </summary>
		/// <param name="configuredBagRewardCount">The configured reward count.</param>
		/// <param name="configuredBagFailureCount">The configured failure count.</param>
		/// <param name="bag">The obtained bag.</param>
		/// <returns>Whether bag could be created (<see langword="true"/>) or not (<see langword="false"/>).</returns>
		/// <remarks>Assigns <see cref="currentBag"/>.</remarks>
		private bool TryCreateBag(int configuredBagRewardCount, int configuredBagFailureCount) {
			if(this.IsDepleted)
				return false;

			this.usedBags++;

			bool shouldTrim = !this.onlyTrimLastBag || (!this.infinite && this.usedBags >= this.totalBags);
			this.currentBag = new(
				configuredBagRewardCount,
				configuredBagFailureCount,
				config: new(
					RNG: this.rng,
					Trim: shouldTrim));

			return true;
		}
	}
}
