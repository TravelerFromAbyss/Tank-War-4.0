using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PlayerInfoScript : MonoBehaviour
    {
        // Values
        [Header("Values")]
        public float defX = -1400;
        public float defY = 1054;
        
        // Interactions
        [Header("Player")]
        [SerializeField] private int playerID;
        private GameObject _player;
        private Tank.TankScript _playerTank;
        
        [Header("Children Component")]
        public Image hp;
        public Image ammunition;
        public Image mine;
        
        // Start is called before the first frame update
        private void Start()
        {
            switch (playerID)
            {
                case 0:
                    GetComponent<RectTransform>().anchoredPosition = new Vector3(defX, defY, 0);
                    GetComponent<RectTransform>().rotation = Quaternion.identity;
                    break;
                case 1:
                    GetComponent<RectTransform>().anchoredPosition = -new Vector3(defX, defY, 0);
                    GetComponent<RectTransform>().rotation = Quaternion.Euler(0, 0, 180);
                    break;
                default:
                    Debug.LogError($"Failed to create player bar for player {playerID}");
                    gameObject.SetActive(false);
                    break;
            }
            _playerTank = _player.GetComponent<Tank.TankScript>();
        }
     
        // Update is called once per frame
        private void Update()
        {
            hp.fillAmount = _playerTank.hp / _playerTank.maxHp;
            ammunition.fillAmount = _playerTank.ammunition / (float)_playerTank.maxAmmunition;
            mine.fillAmount = _playerTank.mine / (float)_playerTank.maxMine;
        }

        public void Initialize(int id, GameObject player)
        {
            playerID = id;
            _player = player;
        }
    }
}

