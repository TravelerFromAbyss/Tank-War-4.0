using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class GameRunningScript : MonoBehaviour
{
    // Values
    [Header("pickups")]
    public string[] pickupNames =
    {
        "HP+", 
        "Shell+",
        "Mine+",
        "Double",
        "Tracing",
        "Vampire"
    };
    
    // Interactions
    [Header("Interactions")]
    public MapGeneration mapManager;
    public GameInitiationScript gameInit;
    public GameObject[] pickupPrefs;
    
    // Start is called before the first frame update
    private void Start()
    {
        pickupPrefs = new GameObject[pickupNames.Length];
        for (var i = 0; i < pickupNames.Length; i++)
        {
            pickupPrefs[i] = Resources.Load<GameObject>("Prefabs/pickups/" + pickupNames[i]);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        for (var i = 0; i < pickupNames.Length; i++)
        {
            var tp = pickupPrefs[i].GetComponent<Pickups.Pickups>().GetType();
            var tau0Field = tp.GetField("Tau0", BindingFlags.Public | BindingFlags.Static);
            var nMaxField = tp.GetField("NMax", BindingFlags.Public | BindingFlags.Static);
            var numField =  tp.GetField("Num", BindingFlags.Public | BindingFlags.Static);
            if (tau0Field != null && nMaxField != null && numField != null)
            {
                var tau0 = (float)tau0Field.GetValue(null);
                var nMax = (int)nMaxField.GetValue(null);
                var num = (int)numField.GetValue(null);
                var prob = 1 / tau0 * (1.0f - num / (float)nMax) *
                           Time.deltaTime;
                
                if (Random.value < prob)
                {
                    CreatePickup(i, numField);
                }
            }
        }
    }

    private void CreatePickup(int pickup, FieldInfo numField)
    {
        int iMax = mapManager.selectedMap.Length, jMax = mapManager.selectedMap[0].Length;
        for (var t = 0; t <= 100; t++)
        {
            int i = Random.Range(0, iMax), j = Random.Range(0, jMax);
            if (mapManager.currentMap[i][j] != ' ') continue;
            // If there's space available:
            var pos = new Vector3((j - jMax / 2.0f + 0.5f) * 4.4f * 0.8f, (iMax / 2.0f - i - 0.5f) * 3.6f * 0.8f, 1);
            mapManager.currentMap[i][j] = (char)('A' + pickup);
            var obj = Instantiate(pickupPrefs[pickup], pos, Quaternion.identity, transform);
            obj.GetComponent<Pickups.Pickups>().Initialize(i,  j, pickupNames[pickup], gameInit.playerTanks, gameObject);
            numField.SetValue(null, (int)numField.GetValue(null) + 1);
            break;
        }
        
    }
}
