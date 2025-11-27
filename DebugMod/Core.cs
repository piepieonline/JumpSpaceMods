using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppKeepsake;
using Il2CppKeepsake.Pickupables.GenericWeapon;
using MelonLoader;


[assembly: MelonInfo(typeof(DebugMod.Core), "DebugMod", "1.0.0", "Piepieonline", null)]
[assembly: MelonGame(null, null)]

namespace DebugMod
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Initialized.");
        }
    }

    [HarmonyPatch(typeof(PlayerController), "OnEnable")]
    internal class PlayerControllerPatch
    {
        private static void Postfix(PlayerController __instance)
        {
            PickupableItem_Data startItem = __instance.m_StartItem;
            if (!((Object)(object)startItem == (Object)null))
            {
                PickupableItem_Data_GenericWeapon val = startItem.TryCast<PickupableItem_Data_GenericWeapon>();
                if (val && val.name == "Pickupable_MateriaGun_WeaponData" && val.m_SingleFire)
                {
                    val.m_SingleFire = false;
                    val.m_FireRate = 0.15f;
                    ((MelonBase)Melon<Core>.Instance).LoggerInstance.Msg("Multitool changed to automatic");
                }
            }
        }
    }
}