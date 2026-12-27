using System;
using System.Collections.Generic;
using System.Globalization;
using EFT.InventoryLogic;

namespace SearchBarExtended.Patch
{
	internal readonly record struct TraderFields(bool Name, bool ShortName, bool Description, bool Stats, bool Effects);

	// Scoped to one trader screen. Evaluate optional native delegates only on
	// demand, then reuse the formatted labels while the player edits the query.
	internal sealed class TraderItemIndex
	{
		private readonly Dictionary<IntPtr, string[]> _details = new();
		private IntPtr _assortment;
		private TraderFields _fields;
		private string _language;
		private bool _reported;

		internal void Begin(IntPtr assortment, TraderFields fields)
		{
			if (_assortment == assortment && _fields == fields && _language == LanguageText.Code) return;
			_details.Clear();
			_assortment = assortment;
			_fields = fields;
			_language = LanguageText.Code;
		}

		internal bool Matches(Item item, string query, bool literal)
		{
			var template = item?.Template;
			if (template == null) return false;
			bool Label(string key) => TraderName.Matches(ProductName.LocalizedText(key), query, literal);
			if ((_fields.Name && Label(template.NameLocalizationKey)) ||
				(_fields.ShortName && Label(template.ShortNameLocalizationKey)) ||
				(_fields.Description && Label(template.DescriptionLocalizationKey))) return true;
			if (!_fields.Stats && !_fields.Effects) return false;

			if (!_details.TryGetValue(item.Pointer, out var lines))
				_details[item.Pointer] = lines = ReadDetails(item);
			foreach (string line in lines)
				if (TraderName.Matches(line, query, literal)) return true;
			return false;
		}

		private string[] ReadDetails(Item item)
		{
			var lines = new List<string>();
			if (_fields.Stats)
			{
				// The total weight of a trader's stock is not the weight of one item.
				string weight = item.Weight.ToString("0.###", CultureInfo.InvariantCulture);
				lines.Add((ProductName.LocalizedText("WEIGHT") ?? "Weight") + " " + weight + " kg");
				// The ammo inspection panel can add these rows after the trader grid opens.
				var ammo = item.Template.TryCast<AmmoTemplate>();
				if (ammo != null)
				{
					lines.Add((ProductName.LocalizedText("MAX AMMO DAMAGE") ?? "Damage") + " " + ammo.Damage);
					lines.Add((ProductName.LocalizedText("AMMO PENETRATION POWER") ?? "Penetration") + " " + ammo.PenetrationPower);
					lines.Add((ProductName.LocalizedText("BULLET SPEED") ?? "Bullet speed") + " " +
						ammo.InitialSpeed.ToString("0.###", CultureInfo.InvariantCulture));
				}
			}

			var attributes = item.Attributes;
			if (attributes == null) return lines.ToArray();
			foreach (var attribute in attributes)
			{
				if (attribute == null) continue;
				try
				{
					// EFT builds medical, food and stimulant rows from different enum
					// types. Classify by the source type, independent of game language.
					string kind = attribute.Id?.GetIl2CppType().Name;
					bool effect = kind is "EHealthFactorType" or "EDamageEffectType" or "EStimulatorBuffType";
					if (effect ? !_fields.Effects : !_fields.Stats) continue;
					string name = attribute.DisplayName;
					name = ProductName.LocalizedText(name) ??
						(effect ? ProductName.LocalizedText("UI/HealthTreatmentName_" + name) : null) ?? name;
					string value = attribute.IsTextValueDisplayable ? attribute.StringValue?.Invoke() : null;
					if (!string.IsNullOrWhiteSpace(name) || !string.IsNullOrWhiteSpace(value))
						lines.Add((name + " " + value).Trim());
					if (!attribute.IsTextValueDisplayable) continue;
					string full = attribute.FullStringValue?.Invoke();
					if (!string.IsNullOrWhiteSpace(full) && full != value) lines.Add(full);
				}
				catch (Exception ex)
				{
					// A malformed custom attribute must not interrupt the rest of the grid.
					if (_reported) continue;
					_reported = true;
					SearchBarExtendedPlugin.LogInfo("Skipped a trader item attribute: " + ex.Message);
				}
			}
			return lines.ToArray();
		}
	}
}
