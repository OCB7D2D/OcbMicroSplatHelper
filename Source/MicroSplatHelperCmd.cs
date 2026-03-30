using System.Collections.Generic;
using System.IO;

public class MicroSplatHelperCmd : ConsoleCmdAbstract
{

    // ####################################################################
    // ####################################################################

    public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
    {
        if (_params.Count == 1)
        {
            if (_params[0] == "layers")
            {
                World world = GameManager.Instance.World;
                var player = world.GetPrimaryPlayer();
                var xui = LocalPlayerUI.GetUIForPlayer(player).xui;
                var wm = xui.playerUI.windowManager;
                wm.Open("msplatLayerCfg", false/*, true, false*/);
                wm.Close("msplatShaderCfg");
                wm.Close("msplatTextureCfg");
            }
            else if (_params[0] == "shader")
            {
                World world = GameManager.Instance.World;
                var player = world.GetPrimaryPlayer();
                var xui = LocalPlayerUI.GetUIForPlayer(player).xui;
                var wm = xui.playerUI.windowManager;
                wm.Open("msplatShaderCfg", false/*, true, false*/);
                wm.Close("msplatLayerCfg");
                wm.Close("msplatTextureCfg");
            }
            else if (_params[0] == "textures")
            {
                World world = GameManager.Instance.World;
                var player = world.GetPrimaryPlayer();
                var xui = LocalPlayerUI.GetUIForPlayer(player).xui;
                var wm = xui.playerUI.windowManager;
                wm.Open("msplatTextureCfg", false/*, true, false*/);
                wm.Close("msplatLayerCfg");
                wm.Close("msplatShaderCfg");
            }
            else if (_params[0] == "close")
            {
                World world = GameManager.Instance.World;
                var player = world.GetPrimaryPlayer();
                var xui = LocalPlayerUI.GetUIForPlayer(player).xui;
                var wm = xui.playerUI.windowManager;
                wm.Close("msplatLayerCfg");
                wm.Close("msplatShaderCfg");
                wm.Close("msplatTextureCfg");
            }
            else if (_params[0] == "save")
            {
                var mod = OcbMicroSplatHelper.ModInstance;
                var path = Path.Join(mod.Path, "Config/worldglobal.xml");
                var layers = VoxelMeshTerrain.msProcData;
                using (StreamWriter output = new StreamWriter(path))
                {
                    output.WriteLine("<configs><append xpath=\"/worldglobal\">");
                    output.WriteLine("  <biomes-config world=\"*\">");
                    for (int i = 0; i < layers.layers.Count; i++)
                    {
                        MicroSplatDumpCfg.DumpLayerCfg(output, layers, i, "      ");
                    }
                    output.WriteLine("  </biomes-config>");
                    output.WriteLine("</append></configs>");
                }
            }
            else if (_params[0] == "delete")
            {
                var mod = OcbMicroSplatHelper.ModInstance;
                File.Delete(Path.Join(mod.Path, "Config/worldglobal.xml"));
            }
        }
        else
        {
            Log.Warning("Must provide a command (open/close/save)");
        }
    }

    // ####################################################################
    // ####################################################################

    public override string[] getCommands()
    {
        return new string[] { "msph" };
    }

    public override string getDescription()
    {
        return "OCB microsplat WYSIWYG configurator";
    }

    // ####################################################################
    // ####################################################################

}

