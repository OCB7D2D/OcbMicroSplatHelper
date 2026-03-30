using HarmonyLib;
using MusicUtils;
using System;
using System.Reflection;
using UnityEngine;

public static class MicroSplatHelper
{

    // ####################################################################
    // ####################################################################

    public enum Biome
    {
        Biome1 = 0,
        Biome2 = 1,
        Biome3 = 2,
        Biome4 = 3,
        Biome5 = 4,
        Biome6 = 5,
        Biome7 = 6,
        Biome8 = 7,
        Biome9 = 8,
        Biome10 = 9,
        Biome11 = 10,
        Biome12 = 11,
        Biome13 = 12,
        Biome14 = 13,
        Biome15 = 14,
        Biome16 = 15,
    }

    public static Vector4[] BiomeColMap = new Vector4[16]
    {
        new Vector4(1,0,0,0),
        new Vector4(0,1,0,0),
        new Vector4(0,0,1,0),
        new Vector4(0,0,0,1),
        new Vector4(0,0,0,0),
        new Vector4(1,1,0,0),
        new Vector4(1,0,1,0),
        new Vector4(1,0,0,1),
        new Vector4(0,1,1,0),
        new Vector4(0,1,0,1),
        new Vector4(0,0,1,1),
        new Vector4(1,1,1,0),
        new Vector4(1,1,0,1),
        new Vector4(1,0,1,1),
        new Vector4(0,1,1,1),
        new Vector4(1,1,1,1),
    };


    public static byte BiomeWeightsToIndex(Vector4 w1, Vector4 w2)
    {
        for (byte i = 0; i < BiomeColMap.Length; i++)
        {
            if (w1 != BiomeColMap[i]) continue;
            // if (w1 != BiomeColMap[i].Item1) continue;
            // if (w2 != BiomeColMap[i].Item2) continue;
            return i;
        }
        return 255;
    }

    // ####################################################################
    // ####################################################################

    public enum Texture
    {
        Texture0 = 0, Texture1 = 1, Texture2 = 2, Texture3 = 3, Texture4 = 4, Texture5 = 5, Texture6 = 6, Texture7 = 7,
        Texture8 = 8, Texture9 = 9, Texture10 = 10, Texture11 = 11, Texture12 = 12, Texture13 = 13, Texture14 = 14, Texture15 = 15,
        Texture16 = 16, Texture17 = 17, Texture18 = 18, Texture19 = 19, Texture20 = 20, Texture21 = 21, Texture22 = 22, Texture23 = 23,
        Texture24 = 24, Texture25 = 25, Texture26 = 26, Texture27 = 27, Texture28 = 28, Texture29 = 29, Texture30 = 30, Texture31 = 31,
    }

    // ####################################################################
    // ####################################################################

    public enum KeyFrames
    {
        None = 0,
        One = 1,
        Two = 2,
        Three = 3,
        Four = 4,
    }

    // ####################################################################
    // ####################################################################

}

public class OcbMicroSplatHelper : IModApi
{

    // ####################################################################
    // ####################################################################

    public static Mod ModInstance;

    // ####################################################################
    // ####################################################################

    public void InitMod(Mod mod)
    {
        Harmony harmony = new Harmony(GetType().ToString());
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        ModInstance = mod;
    }

    // ####################################################################
    // ####################################################################

}