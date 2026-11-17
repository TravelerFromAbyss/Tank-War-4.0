using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class MapGeneration : MonoBehaviour
{
    // Values
    public string mapPath;
    private readonly List<string> _mapFiles = new List<string>();
    
    public char[][] selectedMap;
    public char[][] currentMap;

    public int playerNum; 
    public Vector3[] playerPositions;
    public int[] playerInitDirections;

    private readonly Dictionary<char, string> _blockType = new Dictionary<char, string>
    {
        {'b', "brick"},
        {'r', "rock"},
        {'s', "shrub"},
        {'#', "hard_rock"},
        {'w', "water"}
    };

    private readonly Dictionary<char, float> _blockHealth = new Dictionary<char, float>
    {
        {'b', 100.0f},
        {'r', 200.0f},
        {'s', 100.0f},
        {'#', 10000.0f},
        {'w', 100.0f}
    };
    
    // Interactions
    public GameObject brickPrefab, rockPrefab, shrubPrefab, hardRockPrefab, waterPrefab;
    private Dictionary<char, GameObject> _blockObject;

    private void Awake()
    {
        mapPath = Path.Combine(Application.dataPath, "Resources\\maps");
        _blockObject = new Dictionary<char, GameObject>
        {
            {'b', brickPrefab},
            {'r', rockPrefab},
            {'s', shrubPrefab},
            {'#', hardRockPrefab},
            {'w', waterPrefab}
        };
        LoadMaps();
    }

    private void LoadMaps()
    {
        if (!Directory.Exists(mapPath))
        {
            Debug.LogError("Map folder not found: " + mapPath);
            return;
        }
        
        var files = Directory.GetFiles(mapPath, "*.txt");
        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);
            if (!fileName.StartsWith("map_")) continue;
            _mapFiles.Add(fileName);
        }
    }

    public void Generate(int mapFileNum)
    {
        var path = Path.Combine(Application.dataPath, "Resources/maps", _mapFiles[mapFileNum]);
        var lines = File.ReadAllLines(path);
        
        var iMax = lines.Length - 2;
        var jMax = lines.Max(s => s.Length);

        for (var j = lines[0].IndexOf(':') + 2; j < lines[0].Length; j++)
        {
            if ('0' <= lines[0][j] && lines[0][j] <= '9')
            {
                playerNum = playerNum * 10 + (lines[0][j] - '0');
            }
        }

        selectedMap = new char[lines.Length - 2][];
        currentMap = new char[lines.Length - 2][];
        playerPositions = new Vector3[playerNum];
        playerInitDirections = new int[playerNum];
        
        for (var i = 1; i < lines.Length - 1; i++)
        {
            selectedMap[i - 1] = lines[i].ToCharArray();
            currentMap[i - 1] = lines[i].ToCharArray();
            for (var j = 0; j < lines[i].Length; j++)
            {
                var block = lines[i][j];
                if (_blockType.TryGetValue(block, out var value))
                {
                    var pos = new Vector3((j - jMax / 2.0f + 0.5f) * 4.4f * 0.8f, (iMax / 2.0f - i + 0.5f) * 3.6f * 0.8f, _blockObject[block].transform.position.z);
                    var obj = Instantiate(_blockObject[block], pos, Quaternion.identity, transform);
                    obj.GetComponent<Destructible.Destructible>().Initialize(i - 1, j, value, _blockHealth[block], gameObject);
                }
                else if (block is >= '0' and <= '9')
                {
                    var n = (block- '1');
                    playerPositions[n] = new Vector3((j - jMax / 2.0f + 0.5f) * 4.4f * 0.8f, (iMax / 2.0f - i + 0.5f) * 3.6f * 0.8f, 0.0f);
                    currentMap[i - 1][j] = ' ';
                }
            }
        }
        
        for (var j = 0; j < lines[^1].Length; j++)
        {
            playerInitDirections[j] = (lines[^1][j] - '0');
        }
    }

    public void UpdateCurrentMap(int i, int j, char oriVal, char newVal)
    {
        if (currentMap[i][j] != oriVal) return;
        currentMap[i][j] = newVal;
    }
}
