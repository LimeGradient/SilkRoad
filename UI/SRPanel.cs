using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        protected override void ConstructPanelContent()
        {
            CreateStyleOptions();
        }
        
        private void CreateCheatOptions()
        {

        }

        private void CreateStyleOptions()
        {
            Text styleOptionsHeader = UIFactory.CreateLabel(ContentRoot, "StyleOptionsHeader", "Visual", TextAnchor.MiddleLeft, fontSize: 36);
            UIFactory.SetLayoutElement(styleOptionsHeader.gameObject, minWidth: 500, flexibleWidth: 0);

            // Menu Style Selector
            GameObject menuStyleGroup = UIFactory.CreateHorizontalGroup(ContentRoot, "MenuStyleSelectRow", false, true, true, true, 2, new Vector4(2, 2, 2, 2));
            UIFactory.SetLayoutElement(menuStyleGroup, minHeight: 25, flexibleHeight: 0);

            Text menuStyleLabel = UIFactory.CreateLabel(menuStyleGroup, "MenuStyleSelectLabel", "Menu Style: ", TextAnchor.MiddleLeft);
            UIFactory.SetLayoutElement(menuStyleLabel.gameObject, minWidth: 110, flexibleWidth: 0);

            GameObject menuStyleDropObj = UIFactory.CreateDropdown(menuStyleGroup, "MenuStyleDropdown", out Dropdown menuStyleSwitcher, "Menu Style", 14, null);
            UIFactory.SetLayoutElement(menuStyleDropObj, minHeight: 25, minWidth: 200);
            foreach (MenuStyles.MenuStyle style in MenuStyles.Instance.Styles)
            {
                string name = style.DisplayName.Split("_", StringSplitOptions.None).Last();
                name = char.ToUpper(name[0]) + name.Substring(1).ToLower();
                Dropdown.OptionData option = new(name);
                menuStyleSwitcher.options.Add(option);
            }
            menuStyleSwitcher.onValueChanged.AddListener((int index) => { MenuStyles.Instance.SetStyle(index, true); });
        }
    }
}
