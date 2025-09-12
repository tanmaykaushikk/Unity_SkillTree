using System.Collections.Generic;
using UnityEngine;

namespace RPGGame
{
    [CreateAssetMenu(menuName = "RPG Generator/Player/Create Skill")]
    public class Skills : ScriptableObject
    {
        public string Description;
        public Sprite Icon;
        public int LevelNeeded;
        public int XPNeeded;
        public List<PlayerAttributes> AffectedAttributes = new List<PlayerAttributes>();

        public void SetValues(GameObject SkillDisplayObject, PlayerStats Player)
        {
            if (Player)
            {
                CheckSkills(Player);
            }

            if (SkillDisplayObject)
            {
                SkillsDisplay SD = SkillDisplayObject.GetComponent<SkillsDisplay>();
                SD.skillName.text = name;
                // if (SD.skillDescription)
                // {
                //     SD.skillDescription.text = Description;
                // }
                if (SD.skillIcon)
                {
                    SD.skillIcon.sprite = Icon;
                }
                if (SD.skillLevel)
                {
                    SD.skillLevel.text = LevelNeeded.ToString();
                }
                if (SD.skillXPNeeded)
                {
                    SD.skillXPNeeded.text = XPNeeded.ToString() + "XP";
                }
                if (SD.skillAttribute)
                {
                    SD.skillAttribute.text = AffectedAttributes[0].attribute.ToString();
                }
                if (SD.skillAttrAmount)
                {
                    SD.skillAttrAmount.text = "+" + AffectedAttributes[0].amount.ToString();
                }
            }
        }

        public bool CheckSkills(PlayerStats Player)
        {
            if (Player.PlayerLevel < LevelNeeded)
            {
                return false;
            }
            if (Player.PlayerXP < XPNeeded)
            {
                return false;
            }
            return true;
        }

        public bool EnableSkill(PlayerStats Player)
        {
            List<Skills>.Enumerator skills = Player.PlayerSkills.GetEnumerator();
            while (skills.MoveNext())
            {
                var CurrSkill = skills.Current;
                if (CurrSkill.name == this.name)
                {
                    return true;
                }
            }
            return false;
        }

        // Get a new skill
        public bool GetSkill(PlayerStats Player)
        {
            int i = 0;
            // List through all the skills attributes
            List<PlayerAttributes>.Enumerator attributes = AffectedAttributes.GetEnumerator();
            while (attributes.MoveNext())
            {
                //List through the Players Attributes and match the skill attribute
                List<PlayerAttributes>.Enumerator PlayerAttr = Player.Attributes.GetEnumerator();
                while (PlayerAttr.MoveNext())
                {
                    if (attributes.Current.attribute.name.ToString() == PlayerAttr.Current.attribute.name.ToString())
                    {
                        //update the player attributes
                        PlayerAttr.Current.amount += attributes.Current.amount;
                        //mark that attributes was updated
                        i++;
                    }
                }
                if (i > 0)
                {
                    // reduce XP from the player
                    Player.PlayerXP -= this.XPNeeded;
                    // add to the list of skills
                    Player.PlayerSkills.Add(this);
                    return true;
                }
            }
            return false;
        }

    }

}
