using Modding;
using Satchel;
using UnityEngine;
namespace RadianceSwordRainSpeedFixer;

public class RadianceSwordRainSpeedFixer : Mod, IGlobalSettings<Settings>, IMenuMod
{
    public RadianceSwordRainSpeedFixer() : base("RadianceSwordRainSpeedFixer")
    {
    }
    public override string GetVersion() => "1.0.0.0";

    public bool ToggleButtonInsideMenu => true;

    public Settings mySetting = new();

    public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
    {
        base.Initialize(preloadedObjects);
        Log($"{nameof(RadianceSwordRainSpeedFixer)} Initialized");
        On.PlayMakerFSM.Start += FixSpeed;
    }

    private void FixSpeed(On.PlayMakerFSM.orig_Start orig, PlayMakerFSM self)
    {
        if (mySetting.on)
        {
            if (self.gameObject.name == "Absolute Radiance" && self.FsmName == "Control")
            {
                self.AddCustomAction("Rage Comb", (fsm) =>
                {
                    fsm.FsmVariables.FindFsmGameObject("Attack Obj").Value.LocateMyFSM("Control").FsmVariables.FindFsmBool("Radiant").Value = true;
                });
            }
        }
        orig(self);
    }

    public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
    {
        List<IMenuMod.MenuEntry> menus = new();
        menus.Add(
            new()
            {
                Values = new string[]
                {
                    Language.Language.Get("MOH_ON", "MainMenu"),
                    Language.Language.Get("MOH_OFF", "MainMenu"),
                },
                Saver = i => mySetting.on = i == 0,
                Loader = () => mySetting.on ? 0 : 1
            }
        );
        return menus;
    }

    public void OnLoadGlobal(Settings s) => mySetting = s;

    public Settings OnSaveGlobal() => mySetting;

}
