using Bifrost.ConstEnum;
using ItemsAPI.Builders;
using ItemsAPI.Descriptors;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(KeepMyMoney.KeepMyMoney), "KeepMyMoney", "0.1.1", "Shlygly", null)]
[assembly: MelonGame("ReLUGames", "MIMESIS")]

namespace KeepMyMoney
{
    public class KeepMyMoney : MelonMod
    {
        private AssetBundle bundle;

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Loading asset bundle...");
            if (!LoadAssetBundle())
            {
                LoggerInstance.Error("Can't load asset bundle !");
                return;
            }
            ItemBuilder.RegisterAssetBundle(bundle);

            LoggerInstance.Msg("Adding new acknowledgments of debt...");
            List<(int price, Vector3 position)> debts =
            [
                (10,  new Vector3(-1.85699952f,-0.0500000007f,25.0300007f)),
                (50,  new Vector3(-0.31199944f,-0.0469999984f,25.0419998f)),
                (100,  new Vector3(1.21000004f,-0.0399999991f,25.0340004f)),
            ];
            foreach ((int price, Vector3 position) debt in debts)
            {
                ItemDescriptor item = new ConsumableItemDescriptor(
                    $"consumable_iou_{debt.price}",
                    $"assets/shlygly/keepmymoney/prefab_consumable_iou_{debt.price}.prefab",
                    "Acknowledgment of debt"
                )
                {
                    DefaultVendingMachineTooltip = "Store your money for a later quota. Sells back for the same value.",
                    IconSpriteAssetId = $"assets/shlygly/keepmymoney/icon_{debt.price}.png",
                    MinPrice = debt.price,
                    MaxPrice = debt.price,
                    Weight = 5,
                    AttachSocketName = "holdWeaponSocket",
                    PuppetHandheldState = PuppetHandheldState.OneHandedScrap,
                }
                .AddLocalizedItemName(new Dictionary<string, string>{
                    { "ar", "إقرار بالدين" },
                    { "de", "Schuldanerkenntnis" },
                    { "es", "Reconocimiento de deuda" },
                    { "fr", "Reconnaissance de dette" },
                    { "it", "Riconoscimento di debito" },
                    { "ja", "債務承認書" },
                    { "ko", "채무 확인서" },
                    { "pl", "Uznanie długu" },
                    { "pt_br", "Reconhecimento de dívida" },
                    { "ru", "Долговая расписка" },
                    { "th", "หนังสือรับสภาพหนี้" },
                    { "tr", "Borç kabul belgesi" },
                    { "uk", "Боргова розписка" },
                    { "vi", "Giấy xác nhận nợ" },
                    { "zh_cn", "债务确认书" },
                    { "zh_tw", "債務確認書" }
                })
                .AddLocalizedVendingMachineTooltip(new Dictionary<string, string> {
                    { "ar", "احتفظ بأموالك لحصة لاحقة. يُباع بنفس القيمة." },
                    { "de", "Bewahre dein Geld für eine spätere Quote auf. Wird zum gleichen Wert verkauft." },
                    { "es", "Guarda tu dinero para una cuota futura. Se vende por el mismo valor." },
                    { "fr", "Garde ton argent pour un quota futur. Se revend à la même valeur." },
                    { "it", "Conserva i tuoi soldi per una quota futura. Si rivende allo stesso valore." },
                    { "ja", "後のノルマ用にお金を保管する。同じ価値で売れる。" },
                    { "ko", "나중의 할당량을 위해 돈을 보관하세요. 같은 가치로 되팔 수 있습니다." },
                    { "pl", "Zachowaj pieniądze na późniejszą normę. Sprzedasz za tę samą wartość." },
                    { "pt_br", "Guarde seu dinheiro para uma cota futura. Revende pelo mesmo valor." },
                    { "ru", "Сохрани деньги для будущей квоты. Продаётся за ту же сумму." },
                    { "th", "เก็บเงินไว้สำหรับโควตาครั้งหน้า ขายคืนได้ในราคาเดิม." },
                    { "tr", "Paranı sonraki kota için sakla. Aynı değere geri satılır." },
                    { "uk", "Збережи гроші для майбутньої квоти. Продається за ту саму суму." },
                    { "vi", "Giữ tiền cho hạn ngạch sau. Bán lại với cùng giá trị." },
                    { "zh_cn", "把钱留到之后的指标。可按相同价值卖回。" },
                    { "zh_tw", "把錢留到之後的指標。可按相同價值賣回。" }
                });
                ItemBuilder.RegisterItem(item);
                VendingMachineBuilder.RegisterVendingMachine(
                    new VendingMachineDescriptor(item, debt.price, debt.position, new Quaternion(0, 1, 0, 0))
                    {
                        ItemScale = 3.5f
                    }
                );
            }

            LoggerInstance.Msg("Acknowledgments of debt added !");
        }

        public bool LoadAssetBundle()
        {
            string bundlePath = Path.Combine(
                Path.GetDirectoryName(GetType().Assembly.Location),
                "keepmymoney"
            );

            LoggerInstance.Msg($"Loading AssetBundle: {bundlePath}");

            if (!File.Exists(bundlePath))
            {
                LoggerInstance.Error($"AssetBundle not found: {bundlePath}");
                return false;
            }

            bundle = AssetBundle.LoadFromFile(bundlePath);

            if (bundle == null)
            {
                LoggerInstance.Error("Failed to load AssetBundle.");
                return false;
            }

            LoggerInstance.Msg("AssetBundle loaded.");

            foreach (var assetName in bundle.GetAllAssetNames())
                LoggerInstance.Msg($"Asset in bundle: {assetName}");

            return true;
        }
    }
}