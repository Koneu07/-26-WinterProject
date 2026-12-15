using UnityEngine;
using System.Collections.Generic;

public class BoardManager : MonoBehaviour
{
    public GameObject tilePrefab;
    public GameObject unitBluePrefab;
    public GameObject unitRedPrefab;
    public int width = 8;
    public int height = 8;

    [Header("試合ルール")]
    public int maxTurns = 10;

    private Tile[,] tiles;
    private List<Unit> allUnits = new List<Unit>();

    private Unit selectedUnit;
    private List<Tile> movableTiles = new List<Tile>();
    private List<Tile> attackableTiles = new List<Tile>();

    private int currentTeam = 0;
    private int currentTurn = 1;
    private int blueScore = 0;
    private int redScore = 0;
    private bool isGameOver = false;
    private string statusMessage = "青チームのキャラクターを動かしてください";

    void Start()
    {
        GenerateBoard();
        SpawnInitialUnits();
    }

    void GenerateBoard()
    {
        tiles = new Tile[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 pos = new Vector3(x, 0, z);
                GameObject obj = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                obj.name = $"Tile_{x}_{z}";

                Tile tile = obj.GetComponent<Tile>();
                Color color = (x + z) % 2 == 0
                    ? new Color(0.85f, 0.85f, 0.85f)
                    : new Color(0.65f, 0.65f, 0.65f);
                tile.Init(x, z, color);

                tiles[x, z] = tile;
            }
        }
    }

    void SpawnInitialUnits()
    {
        SpawnUnit(unitBluePrefab, 0, 2, 1);
        SpawnUnit(unitBluePrefab, 0, 5, 1);
        SpawnUnit(unitRedPrefab, 1, 2, 6);
        SpawnUnit(unitRedPrefab, 1, 5, 6);
    }

    void SpawnUnit(GameObject prefab, int team, int x, int z)
    {
        GameObject obj = Instantiate(prefab);
        Unit unit = obj.GetComponent<Unit>();
        unit.Init(team, x, z);
        tiles[x, z].currentUnit = unit;
        allUnits.Add(unit);
    }

    void Update()
    {   
        if (isGameOver) return;

        if (Input.GetMouseButtonDown(0))
        {   
            if (Input.mousePosition.x < 280 && Input.mousePosition.y > Screen.height - 190)
            {
                return;
            }
            HandleClick();
        }
    }

    void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        Tile clickedTile = hit.collider.GetComponent<Tile>();
        Unit clickedUnit = hit.collider.GetComponent<Unit>();

        if (clickedUnit != null)
        {
            clickedTile = tiles[clickedUnit.x, clickedUnit.z];
        }
        if (clickedTile == null) return;

        if (selectedUnit != null && attackableTiles.Contains(clickedTile))
        {
            AttackTarget(clickedTile.currentUnit);
            return;
        }

        if (selectedUnit != null && movableTiles.Contains(clickedTile))
        {
            MoveSelectedUnit(clickedTile);
            return;
        }

        if (clickedTile.currentUnit != null)
        {
            Unit unit = clickedTile.currentUnit;
            if (unit.team == currentTeam && !unit.hasActed)
            {
                SelectUnit(unit);
                return;
            }
        }

        ClearSelection();
    }

    void SelectUnit(Unit unit)
    {
        ClearSelection();
        selectedUnit = unit;

        tiles[unit.x, unit.z].SetHighlightColor(Color.yellow);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                int distance = Mathf.Abs(x - unit.x) + Mathf.Abs(z - unit.z);

                if (!unit.hasMoved && distance >= 1 && distance <= unit.moveRange && tiles[x, z].currentUnit == null)
                {
                    tiles[x, z].SetHighlightColor(new Color(0.3f, 0.8f, 1f));
                    movableTiles.Add(tiles[x, z]);
                }

                Unit target = tiles[x, z].currentUnit;
                if (distance >= 1 && distance <= unit.attackRange && target != null && target.team != unit.team)
                {
                    tiles[x, z].SetHighlightColor(new Color(1f, 0.35f, 0.35f));
                    attackableTiles.Add(tiles[x, z]);
                }
            }
        }
    }
    
    void MoveSelectedUnit(Tile targetTile)
    {
        Unit movedUnit = selectedUnit;

        tiles[selectedUnit.x, selectedUnit.z].currentUnit = null;
        selectedUnit.SetPosition(targetTile.x, targetTile.z);
        targetTile.currentUnit = movedUnit;
        movedUnit.hasMoved = true;

        SelectUnit(movedUnit);

        if (attackableTiles.Count == 0)
        {
            movedUnit.MarkAsActed();
            ClearSelection();
            CheckAutoEndTurn();
        }
        else
        {
            statusMessage = "赤いタイルで攻撃";
        }
    }

    void AttackTarget(Unit target)
    {
        int damage = Mathf.Max(1, selectedUnit.atk - target.def);
        bool isDefeated = target.TakeDamage(damage);

        Debug.Log($"攻撃！ {damage}ダメージ (相手の残りHP: {target.hp}/{target.maxHp}) ");
        statusMessage = $"攻撃! -{damage} HP (残り: {target.hp})";

        if (isDefeated)
        {
            tiles[target.x, target.z].currentUnit = null;
            allUnits.Remove(target);
            Destroy(target.gameObject);

            if (currentTeam == 0)
            {
                blueScore += target.bountyPoints;
            }
            else
            {
                redScore += target.bountyPoints;
            }

            Debug.Log($"撃破！ +{target.bountyPoints}ポイント獲得！");
            statusMessage = $"撃破！ 撃破ポイント→ +{target.bountyPoints} pt";
        }

        selectedUnit.MarkAsActed();
        ClearSelection();

        if (!HasRemainingUnits(1 - currentTeam))
        {
            EndGame();
            return;
        }

        CheckAutoEndTurn();
    }

    bool HasRemainingUnits(int team)
    {
        foreach (Unit u in allUnits)
        {
            if (u.team == team) return true;
        }
        return false;
    }

    void CheckAutoEndTurn()
    {
        foreach (Unit u in allUnits)
        {
            if (u.team == currentTeam && !u.hasActed)
            {
                return;
            }
        }
        EndTurn();
    }

    void EndTurn()
    {
        if (isGameOver) return;

        ClearSelection();
        
        if (currentTeam == 0)
        {
            currentTeam = 1;
            statusMessage = "赤チームのターン";
        }
        else
        {
            if (currentTurn >= maxTurns)
            {
                EndGame();
                return;
            }
            currentTurn++;
            currentTeam = 0;
            statusMessage = "青チームのターン";
        }

        foreach (Unit u in allUnits)
        {
            if (u.team == currentTeam)
            {
                u.ResetTurnState();
            }
        }
    }

    void EndGame()
    {
        isGameOver = true;
        ClearSelection();

        if (blueScore > redScore)
        {
            statusMessage = "青チームの勝ち!";
        }
        else if (redScore > blueScore)
        {
            statusMessage = "赤チームの勝ち!";
        }
        else
        {
            statusMessage = "引き分け!";
        }
        Debug.Log($"試合終了！ 青:{blueScore}pt - 赤:{redScore}pt → {statusMessage}");
    }

    void ClearSelection()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++) 
            {
                tiles[x, z].ResetColor();
            }
        }
        movableTiles.Clear();
        attackableTiles.Clear();
        selectedUnit = null;
    }

    void OnGUI()
    {
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 25;
        titleStyle.fontStyle = FontStyle.Bold;

        GUIStyle textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = 20;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 30;
        buttonStyle.fontStyle = FontStyle.Bold;

        GUI.Box(new Rect(10, 10, 500, 200), "");

        string turnLabel = isGameOver
            ? "GAME OVER"
            : (currentTeam == 0 ? "青チームのターン" : "赤チームのターン");

        GUI.Label(new Rect(22, 18, 480, 32), $"ターン数: {currentTurn} / {maxTurns}   [{turnLabel}]", titleStyle);
        GUI.Label(new Rect(22, 55, 380, 32), $"青チーム: {blueScore} pt   赤チーム: {redScore} pt", textStyle);
        GUI.Label(new Rect(22, 90, 460, 32), statusMessage, textStyle);

        if (!isGameOver)
        {
            if (GUI.Button(new Rect(100, 130, 300, 60), "ターン終了", buttonStyle))
            {
                EndTurn();
            }
        }
    }
}