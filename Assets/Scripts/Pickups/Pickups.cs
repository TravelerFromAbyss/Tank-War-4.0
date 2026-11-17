using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Pickups
{
    public abstract class Pickups : MonoBehaviour
    {
        // Values
        public float pickTime = 0.5f;
        public int[] position = new int[2];
        private Dictionary<GameObject, float> _timer;
        private readonly Dictionary<GameObject, GameObject> _pickupProcesses = new Dictionary<GameObject, GameObject>();
        private readonly HashSet<GameObject> _touchedPlayers = new HashSet<GameObject>();
        
        public string type;
        public bool isPickedUp;

        public static float Tau0 = 0;
        public static int NMax = 0, Num = 0;
        
        // Interactions
        public GameObject creator;
        public GameObject pickupProcessPrefab;
    
        public void Initialize(int i, int j, string tp, GameObject[] playerArray, GameObject cr)
        {
            position = new[] { i, j }; 
            _timer = playerArray.ToList().ToDictionary(key => key, _ => 0f);
            type = tp;
            creator = cr;
            isPickedUp = false;
            pickupProcessPrefab = Resources.Load<GameObject>("Prefabs/UI/PickupProgress");
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            if (isPickedUp) return;
            if (!other.CompareTag("Tank")) return;
            if (!_touchedPlayers.Add(other.gameObject)) return;
            /*
            if (_pickupProcesses.TryGetValue(other.gameObject, out var process))
            {
                process.GetComponent<UIEffect.PickupProcessScript>().Ending(false);
                Debug.Log("bar destroyed");
            }
            */
            _pickupProcesses[other.gameObject] =
                Instantiate(pickupProcessPrefab, transform.position, Quaternion.identity);
            var spriteSeries = other.gameObject.GetComponent<Tank.TankScript>().spriteSeriesName;
            var colorStr = spriteSeries.Split('_')[0];
            _pickupProcesses[other.gameObject].GetComponent<UI.PickupProcessScript>().Initialize(colorStr);
        }

        public void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Tank")) return;
            var tank = other.gameObject;
            _timer[tank] += Time.deltaTime;
            _pickupProcesses[tank].GetComponent<UI.PickupProcessScript>().process = _timer[tank] /  pickTime;
            if (!(_timer[tank] >= pickTime)) return;
            if (!isPickedUp)
            {
                isPickedUp = true;
                _pickupProcesses[tank].GetComponent<UI.PickupProcessScript>().Ending(true);
                foreach (var unused in _timer.Keys.ToList().Where(key => key != tank))
                {
                    _pickupProcesses[tank].GetComponent<UI.PickupProcessScript>().Ending(false);
                }
                PickUpEffect(tank);
            }
            creator.GetComponent<GameRunningScript>().mapManager.currentMap[position[0]][position[1]] = ' ';
            Destroy(gameObject);
        }

        public void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Tank")) return;
            if (isPickedUp) return;
            
            var tank = other.gameObject;
            _touchedPlayers.Remove(other.gameObject);
            _timer[tank] = 0f;
            _pickupProcesses[tank].GetComponent<UI.PickupProcessScript>().Ending(false);
        }

        private void OnDestroy()
        {
            foreach (var bar in _pickupProcesses.Where(bar => bar.Value != null))
            {
                bar.Value.GetComponent<UI.PickupProcessScript>().Ending(false);
            }
        }

        protected abstract void PickUpEffect(GameObject tank);
    }
}
