using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RPGGame
{


    public class SkillsDisplay : MonoBehaviour
    {
        public Skills skill;
        public TextMeshProUGUI skillName;
        private TextMeshProUGUI skillDescription;
        public Image skillIcon;
        public TextMeshProUGUI skillLevel;
        public TextMeshProUGUI skillXPNeeded;
        public TextMeshProUGUI skillAttribute;
        public TextMeshProUGUI skillAttrAmount;

        public Image availableIcon;
        public Image disableIcon;

        public Button m_button;

        private PlayerStats m_PlayerHandler;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            m_PlayerHandler = this.GetComponentInParent<PlayerHandler>().Player;
            //listen for the XP change
            m_PlayerHandler.onXPChange += ReactToChange;
            //listner for level change
            m_PlayerHandler.onLevelChange += ReactToChange;

            if (skill)
            {
                skill.SetValues(this.gameObject, m_PlayerHandler);
            }
            EnableSkills();
        }

        public void EnableSkills()
        {
            //if the player has the skill already, than show it enabled
            if (m_PlayerHandler && skill && skill.EnableSkill(m_PlayerHandler))
            {
                TurnOnSkillIcon();
            }
            // if the player has the skill already, then show it as enabled
            else if (m_PlayerHandler && skill && skill.CheckSkills(m_PlayerHandler))
            {
                this.GetComponent<Button>().interactable = true;
                this.transform.Find("IconParent").Find("Disable").gameObject.SetActive(false);
            }
            else
            {
                TurnOffSkillIcon();
            }
        }

        private void OnEnable()
        {
            EnableSkills();
        }

        // when you click on the skill icon
        public void GetSkill()
        {
            if (skill.GetSkill(m_PlayerHandler))
            {
                TurnOnSkillIcon();
            }
        }

        private void TurnOnSkillIcon()
        {
            // this.GetComponent<Button>().interactable = false;
            // this.transform.Find("IconParent").Find("Available").gameObject.SetActive(false);
            // this.transform.Find("IconParent").Find("Disable").gameObject.SetActive(false);

            // GetComponent<Button>().interactable = false;
            // if (availableIcon) availableIcon.gameObject.SetActive(false);
            // if (disableIcon) disableIcon.gameObject.SetActive(false);

            //  GetComponent<Button>().interactable = false;
            
             m_button.interactable = false;
            if (availableIcon != null) availableIcon.gameObject.SetActive(false);
            if (disableIcon != null) disableIcon.gameObject.SetActive(false);


        }

        private void TurnOffSkillIcon()
        {
            // this.GetComponent<Button>().interactable = false;
            // this.transform.Find("IconParent").Find("Available").gameObject.SetActive(true);
            // this.transform.Find("IconParent").Find("Disable").gameObject.SetActive(true);

            // GetComponent<Button>().interactable = false;
            // if (availableIcon) availableIcon.gameObject.SetActive(true);
            // if (disableIcon) disableIcon.gameObject.SetActive(true);

            // GetComponent<Button>().interactable = false;
            // Button m_button = GetComponent<Button>();
            m_button.interactable = false;

            if (availableIcon != null) availableIcon.gameObject.SetActive(true);
            if (disableIcon != null) disableIcon.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            m_PlayerHandler.onXPChange -= ReactToChange;
        }

        void ReactToChange()
        {

            EnableSkills();
        }
    }
}
