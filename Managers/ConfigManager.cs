using BepInEx;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SilkRoad.Managers
{
    [Serializable]
    public class ConfigManager
    {
        private static ConfigManager instance;
        private static readonly string CONFIG_DIR = Path.Combine(Paths.PluginPath, "dev-limegradient-SilkRoad");
        private static readonly string CONFIG_PATH = Path.Combine(CONFIG_DIR, "data.json");

        public Config config;

        public static ConfigManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ConfigManager();
                }
                return instance;
            }
        }

        public class Setting<T>
        {
            public Setting(string name, string key, T value)
            {
                this.name = name;
                this.key = key;
                this.value = value;
            }

            public string name;
            public string key;
            public T value;
        }

        public class Config
        {
            #region CHEATS
            public Setting<bool> ACHIEVEMENT_BLOCKSUBSYSTEM = new("Block Achievement Subsystem", "achievement.blocksubsystem", false);
            public Setting<int> CHEATS_MAXHEALTH = new("Max Health", "cheats.maxhealth", 10);
            #endregion

            #region MISC
            public Setting<bool> MISC_SKIPINTRO = new("Skip Intro", "misc.skipintro", true);
            #endregion
        }

        public void Initialize()
        {
            if (!Directory.Exists(CONFIG_DIR))
                Directory.CreateDirectory(CONFIG_DIR);

            if (!File.Exists(CONFIG_PATH))
                File.Create(CONFIG_PATH);

            LoadConfig();
        }

        public void SaveConfig()
        {
            string jsonData = JsonUtility.ToJson(config);
            File.WriteAllText(CONFIG_PATH, jsonData);
        }

        public void LoadConfig()
        {
            string configFileData = File.ReadAllText(CONFIG_PATH);
            config = JsonUtility.FromJson<Config>(configFileData);
        }
    }
}
