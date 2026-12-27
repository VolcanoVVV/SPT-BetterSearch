using System;
using EFT.InventoryLogic;
using SearchBarExtended.Patch;

internal static class TraderItemTests
{
	internal static void Run(Action<bool, string> check)
	{
		var index = new TraderItemIndex();
		int reads = 0;
		var item = new Item
		{
			Attributes = [
				new("EItemAttributeId", "使用时间", () => { reads++; return "3秒"; }),
				new("EDamageEffectType", "HeavyBleeding", () => "<color=#abc>止血</color>"),
				new("EHealthFactorType", "Hydration", () => "+12"),
				new("EStimulatorBuffType", "能量恢复", () => "+0.5", () => "持续60秒")
			]
		};
		for (int bits = 0; bits < 32; bits++)
		{
			var fields = new TraderFields((bits & 1) != 0, (bits & 2) != 0, (bits & 4) != 0, (bits & 8) != 0, (bits & 16) != 0);
			index.Begin(1, fields);
			foreach (var (query, expected) in new (string, bool)[] {
				("战地", fields.Name), ("IFAK", fields.ShortName), ("急救人员", fields.Description),
				("使用时间 3秒", fields.Stats), ("0.35 kg", fields.Stats),
				("大出血", fields.Effects), ("止血", fields.Effects), ("水分 +12", fields.Effects),
				("能量恢复", fields.Effects), ("持续60秒", fields.Effects),
				("医疗", fields.Name || fields.Description) })
				check(index.Matches(item, query, false) == expected, $"trader scope {bits} {query}");
			if (bits < 8) check(reads == 0, "disabled stats should be lazy");
		}
		check(reads == 16, "each stats selection is formatted just once");
		check(index.Matches(item, "dachuxue", false) && !index.Matches(item, "dachuxue", true), "effect literal switch");
		index.Begin(2, new(false, false, false, true, false));
		item.Template = new AmmoTemplate();
		check(index.Matches(item, "穿透力 42", false) && index.Matches(item, "子弹初速 880", true), "ammo stats");
		index.Begin(3, new(false, false, false, true, false));
		item.Template = new ItemTemplate();
		check(!index.Matches(item, "穿透力", false), "refresh when the assortment changes");
	}
}

// Minimal stand-ins for the IL2CPP item APIs used by the trader index.
namespace EFT.InventoryLogic
{
	internal class ItemTemplate
	{
		public string NameLocalizationKey => "战地医疗包";
		public string ShortNameLocalizationKey => "IFAK";
		public string DescriptionLocalizationKey => "供急救人员使用的医疗物资";
		public T TryCast<T>() where T : class => this as T;
	}
	internal sealed class AmmoTemplate : ItemTemplate
	{
		public int Damage => 58;
		public int PenetrationPower => 42;
		public float InitialSpeed => 880;
	}
	internal sealed class Item
	{
		public IntPtr Pointer => 1;
		public ItemTemplate Template = new();
		public float Weight => 0.35f;
		public Attribute[] Attributes;
	}
	internal record Kind(string Name)
	{
		public Kind GetIl2CppType() => this;
	}
	internal record Attribute(string Type, string DisplayName, Func<string> StringValue, Func<string> FullStringValue = null)
	{
		public Kind Id => new(Type);
		public bool IsTextValueDisplayable => true;
	}
}

namespace SearchBarExtended.Patch
{
	internal static class ProductName
	{
		internal static string LocalizedText(string key) => key switch
		{
			"HeavyBleeding" => "大出血", "Hydration" => null, "UI/HealthTreatmentName_Hydration" => "水分",
			"WEIGHT" => "重量", "AMMO PENETRATION POWER" => "穿透力", "BULLET SPEED" => "子弹初速", _ => key
		};
	}
}
