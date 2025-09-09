using HarmonyLib;
using SilkRoad.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.UI;
using UniverseLib.UI;

namespace SilkRoad.UI
{
    public class SRPanel : UniverseLib.UI.Panels.PanelBase
    {
        public SRPanel(UIBase owner) : base(owner) { }

        public override string Name => "SilkRoad Menu";
        public override int MinWidth => 100;
        public override int MinHeight => 200;
        public override Vector2 DefaultAnchorMin => new(0.25f, 0.25f);
        public override Vector2 DefaultAnchorMax => new(0.75f, 0.75f);
        public override bool CanDragAndResize => true;

        private Managers.ConfigManager configManager;

        protected override void ConstructPanelContent()
        {
            configManager = Managers.ConfigManager.Instance;

            CreateCheatOptions();
            AddSpacer(15);
            CreateStyleOptions();
            AddSpacer(15);
            CreateMiscOptions();
        }

        private void CreateCheatOptions()
        {
            Text cheatOptionsHeader = UIFactory.CreateLabel(ContentRoot, "CheatOptionsHeader", "Cheats", TextAnchor.MiddleLeft, fontSize: 36);
            UIFactory.SetLayoutElement(cheatOptionsHeader.gameObject, minWidth: 500, flexibleWidth: 0);
            AddSpacer(10);

            // Achievement Hacks
            GameObject achievementHackGroup = UIFactory.CreateHorizontalGroup(ContentRoot, "AchievementHackGroup", false, true, true, true, 2, new Vector4(2, 2, 2, 2));
            UIFactory.SetLayoutElement(achievementHackGroup, minHeight: 25, flexibleHeight: 0);

            Text achievementHackLabel = UIFactory.CreateLabel(achievementHackGroup, "AwardAchievementsLabel", "Award Achievements: ", TextAnchor.MiddleLeft);
            UIFactory.SetLayoutElement(achievementHackLabel.gameObject, minWidth: 200, flexibleWidth: 0);

            GameObject achievementHackObj = UIFactory.CreateDropdown(achievementHackGroup, "MenuStyleDropdown", out Dropdown achievementHackSwitcher, "Achievement Hack", 14, null);
            UIFactory.SetLayoutElement(achievementHackObj, minHeight: 25, minWidth: 200);
            AchievementsList rawList = Traverse.Create(GameManager.instance.achievementHandler).Field("achievementsList").GetValue() as AchievementsList;
            List<Achievement> achievementsList = Traverse.Create(rawList).Field("achievements").GetValue() as List<Achievement>;
            foreach (Achievement achievement in achievementsList)
            {
                Dropdown.OptionData option = new(Language.Get(achievement.TitleCell, "Achievements"));
                achievementHackSwitcher.options.Add(option);
            }
            achievementHackSwitcher.onValueChanged.AddListener((int index) =>
            {
                GameManager.instance.AwardAchievement(achievementsList[index].PlatformKey);
            });

            AddSpacer(2);

            // Toggle Subsystem
            GameObject toggleSubsystemGroup = UIFactory.CreateHorizontalGroup(ContentRoot, "ToggleSubsystemGroup", false, true, true, true, 2, new Vector4(2, 2, 2, 2));
            UIFactory.SetLayoutElement(toggleSubsystemGroup, minHeight: 25, flexibleHeight: 0);

            GameObject toggleSubsystemObj = UIFactory.CreateToggle(toggleSubsystemGroup, "SubsystemToggle", out Toggle subsystemToggle, out Text toggleSubsystemText);
            UIFactory.SetLayoutElement(toggleSubsystemObj, minWidth: 150, flexibleWidth: 0, minHeight: 25);
            toggleSubsystemText.alignment = TextAnchor.UpperLeft;
            toggleSubsystemText.text = "Block Subsystem";
            subsystemToggle.isOn = configManager.config.ACHIEVEMENT_BLOCKSUBSYSTEM.value;
            subsystemToggle.onValueChanged.AddListener((bool val) =>
            {
                configManager.config.ACHIEVEMENT_BLOCKSUBSYSTEM.value = val;
            });

            AddSpacer(2);

            // Health
            GameObject maxHealthGroup = UIFactory.CreateHorizontalGroup(ContentRoot, "MaxHealthGroup", false, true, true, true, 2, new Vector4(2, 2, 2, 2));
            UIFactory.SetLayoutElement(maxHealthGroup, minHeight: 25, flexibleHeight: 0);

            Text maxHealthLabel = UIFactory.CreateLabel(maxHealthGroup, "MaxHealthLabel", String.Format("Max Health: {0}", PlayerData.instance.health), TextAnchor.MiddleLeft);
            UIFactory.SetLayoutElement(maxHealthLabel.gameObject, minWidth: 200, flexibleWidth: 0);

            GameObject maxHealthSliderObj = UIFactory.CreateSlider(maxHealthGroup, "MaxHealthSlider", out Slider slider);
            UIFactory.SetLayoutElement(maxHealthSliderObj, minHeight: 25, minWidth: 70, flexibleWidth: 70, flexibleHeight: 0);
            slider.minValue = 1;
            slider.maxValue = 100;
            slider.onValueChanged.AddListener((float val) =>
            {
                PlayerData.instance.health = (int)val;
                maxHealthLabel.text = String.Format("Max Health: {0}", PlayerData.instance.health);
            });
        }

        private void CreateStyleOptions()
        {
            Text styleOptionsHeader = UIFactory.CreateLabel(ContentRoot, "StyleOptionsHeader", "Visual", TextAnchor.MiddleLeft, fontSize: 36);
            UIFactory.SetLayoutElement(styleOptionsHeader.gameObject, minWidth: 500, flexibleWidth: 0);
            
            AddSpacer(10);

            // Menu Style Selector
            GameObject menuStyleGroup = UIFactory.CreateHorizontalGroup(ContentRoot, "MenuStyleSelectRow", false, true, true, true, 2, new Vector4(2, 2, 2, 2));
            UIFactory.SetLayoutElement(menuStyleGroup, minHeight: 25, flexibleHeight: 0);

            Text menuStyleLabel = UIFactory.CreateLabel(menuStyleGroup, "MenuStyleSelectLabel", "Menu Style: ", TextAnchor.MiddleLeft);
            UIFactory.SetLayoutElement(menuStyleLabel.gameObject, minWidth: 110, flexibleWidth: 0);

            GameObject menuStyleDropObj = UIFactory.CreateDropdown(menuStyleGroup, "MenuStyleDropdown", out Dropdown menuStyleSwitcher, "Menu Style", 14, null);
            UIFactory.SetLayoutElement(menuStyleDropObj, minHeight: 25, minWidth: 200);

            foreach (MenuStyles.MenuStyle style in MenuStyles.Instance.Styles)
            {
                Dropdown.OptionData option = new(Language.Get(style.DisplayName, "MainMenu"));
                menuStyleSwitcher.options.Add(option);
            }
            menuStyleSwitcher.onValueChanged.AddListener((int index) => { MenuStyles.Instance.SetStyle(index, true); });
        }

        private void CreateMiscOptions()
        {
            Text miscOptionsHeader = UIFactory.CreateLabel(ContentRoot, "MiscOptionsHeader", "Miscellaneous", TextAnchor.MiddleLeft, fontSize: 36);
            UIFactory.SetLayoutElement(miscOptionsHeader.gameObject, minWidth: 500, flexibleWidth: 0);

            AddSpacer(10);

            GameObject skipIntroToggleGroup = UIFactory.CreateHorizontalGroup(ContentRoot, "SkipIntroToggleGroup", false, true, true, true, 2, new Vector4(2, 2, 2, 2));
            UIFactory.SetLayoutElement(skipIntroToggleGroup, minHeight: 25, flexibleHeight: 0);

            GameObject skipIntroToggleObj = UIFactory.CreateToggle(skipIntroToggleGroup, "SkipIntroToggle", out Toggle skipIntroToggle, out Text skipIntroToggleText);
            UIFactory.SetLayoutElement(skipIntroToggleObj, minWidth: 150, flexibleWidth: 0, minHeight: 25);
            skipIntroToggleText.alignment = TextAnchor.UpperLeft;
            skipIntroToggleText.text = "Skip Intro";
            skipIntroToggle.isOn = configManager.config.MISC_SKIPINTRO.value;
            skipIntroToggle.onValueChanged.AddListener((bool val) =>
            {
                configManager.config.MISC_SKIPINTRO.value = val;
            });
        }

        private void AddSpacer(int height)
        {
            GameObject obj = UIFactory.CreateUIObject("Spacer", ContentRoot);
            UIFactory.SetLayoutElement(obj, minHeight: height, flexibleHeight: 0);
        }
    }
}
