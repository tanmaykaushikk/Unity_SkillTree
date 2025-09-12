using System.Collections.Generic;
using UnityEngine;

namespace RPGGame
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Main Player Stats")]
        public int PlayerHP = 50;
        public string PlayerName;

        [SerializeField]
        private int m_PlayerXP = 0;
        public int PlayerXP
        {
            get { return m_PlayerXP; }
            set
            {
                m_PlayerXP = value;
                if (onXPChange != null)
                    onXPChange();
            }
        }

        [SerializeField]
        private int m_PlayerLevel = 1;
        public int PlayerLevel
        {
            get { return m_PlayerLevel; }
            set
            {
                m_PlayerLevel = value;
                if (onLevelChange != null)
                    onLevelChange();
            }
        }



        [Header("Player Attributes")]
        public List<PlayerAttributes> Attributes = new List<PlayerAttributes>();

        [Header("Player Skills Enables")]
        public List<Skills> PlayerSkills = new List<Skills>();

        void Start()
        {

        }
        void Update()
        {

        }

        // delegates for listeners
        public delegate void OnXPChange();
        public event OnXPChange onXPChange;

        public delegate void OnLevelChange();
        public event OnLevelChange onLevelChange;

        // temp test
        public void UpdateLevel(int amount)
        {
            PlayerLevel += amount;
        }
        public void UpdateXP(int amount)
        {
            PlayerXP += amount;
        }

    }
}