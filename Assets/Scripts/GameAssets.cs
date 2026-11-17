using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAssets : MonoBehaviour
{
    
    // Interactions
    private static GameAssets _instance;
    public Transform damagePopup, recoverPopup;

    public static GameAssets Instance
    {
        get {
            if (_instance == null)
                _instance = Instantiate(Resources.Load<GameAssets>("GameAssets")).GetComponent<GameAssets>();
            return _instance;
        }
    }
    
}
