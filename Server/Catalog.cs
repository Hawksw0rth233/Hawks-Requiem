using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Modding.Custom;

namespace Hawks.Requiem;

[Injectable(TypePriority = OnLoadOrder.TraderRegistration + 11)]
public sealed class Catalog(CustomItemService custom, TemplateTable templates, GlobalTable globals, TradersTable traders, BotTable bots, LocaleTable locales) : IOnLoad
{
    const string Host = "633ec7c2a6918cb895019c6c";

    internal static string Key(string name) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
        System.Text.Encoding.UTF8.GetBytes("Hawks.Requiem." + name)))[..24].ToLowerInvariant();

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var shop = traders.GetTrader("5c0647fdd443bc2504c2d371")!.Assort;
        void Add(string name, string donor, int price, string shortName, string en, string ch, string jp,
            string desc, string zh, string ja, string bundle)
        {
            var result = custom.CreateItemFromClone(new NewItemFromCloneDetails
            {
                ItemTplToClone = donor,
                NewId = Key(name),
                NewItemName = "hawks_requiem_" + name,
                ParentId = templates.Items[donor].Parent,
                HandbookParentId = templates.Handbook.Items.First(x => x.Id == donor).ParentId,
                HandbookPriceRoubles = price,
                FleaPriceRoubles = name == "gun"
                    ? Math.Round((double)templates.Prices[Host] * 1.10, MidpointRounding.AwayFromZero)
                    : price * 1.06,
                AddToHandbook = true,
                AddToFleaPriceDb = true,
                Locales = new()
                {
                    ["en"] = new() { Name = en, ShortName = shortName, Description = desc },
                    ["ch"] = new() { Name = ch, ShortName = shortName, Description = zh },
                    ["jp"] = new() { Name = jp, ShortName = shortName, Description = ja }
                }
            });
            if (!result.Success) throw new InvalidDataException(string.Join(", ", result.Errors));
            var p = templates.Items[Key(name)].Properties!;
            p.Name = en;
            p.ShortName = shortName;
            p.Description = desc;
            p.Prefab = p.Prefab! with { Path = bundle + ".bundle" };
            // Prevent untranslated clients from displaying the donor name.
            var prefix = Key(name) + " ";
            foreach (var (language, table) in locales.Global)
                table.AddTransformer(data =>
                {
                    if (data == null) return data;
                    data[prefix + "Name"] = language switch { "ch" => ch, "jp" => jp, _ => en };
                    data[prefix + "ShortName"] = shortName;
                    data[prefix + "Description"] = language switch { "ch" => zh, "jp" => ja, _ => desc };
                    return data;
                });
            var id = Key("offer." + name);
            shop.Items.Add(new Item
            {
                Id = id,
                Template = Key(name),
                ParentId = "hideout",
                SlotId = "hideout",
                Upd = new() { UnlimitedCount = true, StackObjectsCount = 999999 }
            });
            shop.BarterScheme[id] = [[new() { Template = "5449016a4bdc2d6f028b456f", Count = price }]];
            shop.LoyalLevelItems[id] = 3;
        }

        Add("gun", Host, 46000, "Requiem", "Requiem 12.7x55mm revolver",
            "安魂曲 12.7x55 毫米左轮手枪", "レクイエム 12.7x55mm リボルバー",
            "A silver-finished, five-shot revolver built around the RSh-12 action. The barrel lines up with the lowest chamber, putting the bore close to the shooter's hand. The long barrel shroud carries a pair of rails for a sight and a light.",
            "这把银色五发左轮手枪沿用了 RSh-12 的结构。枪管与弹巢最下方的弹膛对齐，使膛轴更靠近握枪的手。枪管护套上下各有一段导轨，可以安装瞄具和战术灯。",
            "RSh-12の機構を採用した銀色の5連発リボルバー。弾倉の最下部から発射することで銃身軸を握り手に近づけている。銃身カバーの上下には照準器とライト用のレールを備える。",
            "weapon_hawks_requiem_container");
        Add("mag", "633ec6ee025b096d320a3b15", 6400, "Requiem 5", "Requiem 12.7x55mm 5-round cylinder",
            "安魂曲 12.7x55 毫米五发弹巢", "レクイエム 12.7x55mm 5連発シリンダー",
            "The Requiem's fluted cylinder swings out to the left. A central extractor lifts all five cases together.",
            "安魂曲左轮手枪的五发弹巢，外壁开有减重槽。向左摆出后，中央退壳杆可一次顶出五枚弹壳。",
            "レクイエム用の軽量化溝付きシリンダー。左側に振り出し、中央のエジェクターで5発分の薬莢をまとめて押し出す。", "mag_hawks_requiem_cylinder_5");
        Add("grip", "633ec8e4025b096d320a3b1e", 1800, "Requiem grip", "Requiem revolver pistol grip",
            "安魂曲左轮手枪握把", "レクイエム リボルバーグリップ",
            "A dark, contoured grip for the Requiem. Its curved backstrap sits high against the web of the hand.",
            "安魂曲左轮手枪的深色握把，背部弧面贴合虎口。",
            "レクイエム用の暗色のグリップ。湾曲した背面が親指と人差し指の間に収まる。", "pistolgrip_hawks_requiem");

        var cylinder = templates.Items[Key("mag")].Properties!;
        // Fika sends cylinder indices. Keep the original chamber order and stable IDs across peers.
        var chambers = cylinder.Slots!.ToArray();
        if (!chambers.Select(c => c.Name).SequenceEqual(Enumerable.Range(0, 5).Select(i => $"camora_{i:D3}")))
            throw new InvalidDataException("Requiem requires the five standard RSh-12 chambers.");
        foreach (var chamber in chambers)
        {
            chamber.Id = Key(chamber.Name!);
            chamber.Parent = Key("mag");
        }

        var gun = templates.Items[Key("gun")].Properties!;
        gun.DefMagType = Key("mag");
        var preset = Key("preset");
        var root = Key("root");
        var items = new List<Item> { new() { Id = root, Template = Key("gun") } };
        foreach (var slot in gun.Slots!)
        {
            slot.Parent = Key("gun");
            slot.Id = Key(slot.Name!);
            if (slot.Name is not ("mod_magazine" or "mod_pistol_grip")) continue;
            var part = slot.Name == "mod_magazine" ? "mag" : "grip";
            slot.Properties!.Filters!.Single().Filter = [Key(part)];
            items.Add(new() { Id = Key("preset." + part), ParentId = root, SlotId = slot.Name, Template = Key(part) });
            shop.Items.Add(new() { Id = Key("fitted." + part), ParentId = Key("offer.gun"), SlotId = slot.Name, Template = Key(part) });
        }
        globals.ItemPresets[preset] = new Preset
        {
            Id = preset,
            Name = "Requiem",
            Type = "Preset",
            Parent = root,
            Encyclopedia = Key("gun"),
            Items = items,
            ChangeWeaponName = false
        };
        foreach (var slot in templates.Items["55d7217a4bdc2d86028b456d"].Properties!.Slots!.Where(s => s.Name == "Holster"))
            foreach (var rule in slot.Properties!.Filters!)
                if (rule.Filter!.Contains(Host)) rule.Filter.Add(Key("gun"));
        foreach (var bot in bots.Types.Values)
        {
            var inv = bot?.BotInventory;
            if (inv?.Equipment == null || inv.Mods == null || inv.Ammo == null) continue;
            foreach (var pool in inv.Equipment.Values)
            {
                if (!pool.TryGetValue(Host, out var weight) || weight <= 0) continue;
                pool[Key("gun")] = Math.Max(1, weight / 5);
                inv.Mods[Key("gun")] = new()
                {
                    ["mod_magazine"] = [Key("mag")],
                    ["mod_pistol_grip"] = [Key("grip")]
                };
            }
        }
        return Task.CompletedTask;
    }
}
