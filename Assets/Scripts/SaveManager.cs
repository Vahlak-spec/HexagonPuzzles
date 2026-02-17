using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager
{
    public static void SaveInt(SaveKey key, int value)
    {
        PlayerPrefs.SetInt(key.ToString(), value);
        PlayerPrefs.Save();
    }
    public static void SaveFloat(SaveKey key, float value)
    {
        PlayerPrefs.SetFloat(key.ToString(), value);
        PlayerPrefs.Save();
    }
    public static int GetInt(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetInt(key.ToString());
        }
        int defV = Array.Find(intSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetInt(key.ToString(), defV);
        return defV;
    }

    public static float GetFloat(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetFloat(key.ToString());
        }
        float defV = Array.Find(floatSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetFloat(key.ToString(), defV);
        return defV;
    }

    private static SaveData[] intSaveDatas =
    {
        new SaveData(SaveKey.TempLevel, 0),
        new SaveData(SaveKey.Record, 0)
    };

    private static SaveData[] floatSaveDatas =
{
        new SaveData(SaveKey.MusicValue, 1),
        new SaveData(SaveKey.SoundFalue, 1),
    };

    public class SaveData
    {
        public SaveData(SaveKey key, int defValue)
        {
            this.key = key;
            this.defaultValue = defValue;
        }

        public SaveKey key;
        public int defaultValue;
    }

    public enum SaveKey
    {
        OpenedLevel,
        TempLevel,

        SoundFalue,
        MusicValue,

        Staged,
        TotalKilled,
        ItemCollected,
        Record
    }
}
