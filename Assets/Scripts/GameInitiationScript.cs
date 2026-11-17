using UnityEngine;

public class GameInitiationScript : MonoBehaviour
{
    // Values
    [Header("Values")]
    public int selectedMap;
    
    public int playerNum;
    public Vector3[] playerPositions;
    public int[] playerInitDirections;
    public string[] playerSprites = {"red_tank", "blue_tank"};
    
    // Interactions
    [Header("Interactions")]
    public MapGeneration mapGenerator;
    
    public GameObject tank;
    public GameObject[] playerTanks;
    public GameObject playerPanelPf;
    public Transform playerInfo;
    
    public CameraTargetManager cameraTargetManager;

    
    // Start is called before the first frame update
    private void Start()
    {
        mapGenerator.Generate(selectedMap);
        
        playerNum = mapGenerator.playerNum;
        playerPositions = mapGenerator.playerPositions;
        playerInitDirections = mapGenerator.playerInitDirections;
        
        playerTanks = new GameObject[playerNum];

        for (var i = 0; i < playerNum; i++)
        {
            playerTanks[i] = Instantiate(tank, playerPositions[i], Quaternion.identity);

            var tankScript = playerTanks[i].GetComponent<Tank.TankScript>();
            tankScript.Initialize(playerInitDirections[i], "Player" + (i + 1), playerSprites[i]);
            tankScript.playerInput.SwitchCurrentActionMap("Player" + (i + 1));
            cameraTargetManager.AddTarget(playerTanks[i].transform, cameraTargetManager.playerWeight, cameraTargetManager.playerRadius);
            
            var panel = Instantiate(playerPanelPf, playerInfo.transform, true);
            panel.GetComponent<UI.PlayerInfoScript>().Initialize(i, playerTanks[i]);
        }
        
    }
}
