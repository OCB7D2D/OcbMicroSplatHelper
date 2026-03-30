using System.Collections.Generic;
using static MicroSplatHelper;

public class XUiC_MicroSplatLayerCfg : XUiControllerOcb
{

    // ####################################################################
    // ####################################################################

    private byte BiomeIdx;

    private XUiC_ComboBoxList<byte> cbxBiomeIdx;

    private XUiC_MicroSplatLayer[] Helpers;

    // ####################################################################
    // ####################################################################

    public override void Init()
    {
        base.Init();
        Helpers = GetChildrenByType<XUiC_MicroSplatLayer>();
        cbxBiomeIdx = (XUiC_ComboBoxList<byte>)GetChildById("cbxBiomeIdx");
        cbxBiomeIdx.OnValueChanged += CbxBiomeIdx_OnValueChanged;
    }

    // ####################################################################
    // ####################################################################

    private void CbxBiomeIdx_OnValueChanged(
        XUiController _sender,
        byte prev, byte value)
    {
        BiomeIdx = value;
        UpdateUI();
    }

    // ####################################################################
    // ####################################################################

    private void UpdateUI()
    {
        HashSet<int> Configs = new HashSet<int>();
        var data = VoxelMeshTerrain.msProcData;
        for (int i = 0; i < data.layers.Count; i++)
        {
            // Check if weights match exactly expected color
            if (data.layers[i].biomeWeights != BiomeColMap[BiomeIdx]) continue;
            // if (data.layers[i].biomeWeights != BiomeColMap[BiomeIdx].Item1) continue;
            // if (data.layers[i].biomeWeights2 != BiomeColMap[BiomeIdx].Item2) continue;
            Configs.Add(i);
        }
        for (int i = 0; i < Helpers.Length; i++)
            Helpers[i].ViewComponent.IsVisible = i < Configs.Count;
        int n = 0; foreach (var cfg in Configs)
            Helpers[n++].LoadBiomeConfig(cfg);
    }

    // ####################################################################
    // ####################################################################

    public override void OnOpen()
    {
        base.OnOpen();
        var data = VoxelMeshTerrain.msProcData;
        SortedSet<byte> biomes = new SortedSet<byte>();
        for (int i = 0; i < data.layers.Count; i++)
        {
            biomes.Add(BiomeWeightsToIndex(
                data.layers[i].biomeWeights,
                data.layers[i].biomeWeights2));
        }
        foreach (byte idx in biomes) {
            cbxBiomeIdx.Elements.Add(idx);
        }
        cbxBiomeIdx.SelectedIndex = 0;
        UpdateUI();
    }

    public override void OnClose()
    {
        base.OnClose();
    }

    // ####################################################################
    // ####################################################################

    public override bool AlwaysUpdate() => true;

    // ####################################################################
    // ####################################################################

}
