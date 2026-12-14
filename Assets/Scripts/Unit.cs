using UnityEngine;

public class Unit : MonoBehaviour
{
    public int team;
    public int x;
    public int z;

    [Header("ステータス")]
    public int maxHp = 20;
    public int hp = 20;
    public int atk = 10;
    public int def = 3;
    public int moveRange = 2;
    public int attackRange = 1;
    public int bountyPoints = 10;

    [HideInInspector] public bool hasMoved = false;
    [HideInInspector] public bool hasActed = false;

    private Renderer unitRenderer;
    private Color baseColor;
    private UnitHealthBar healthBar;

    public void Init(int team, int x, int z)
    {
        this.team = team;
        hp = maxHp;

        unitRenderer = GetComponent<Renderer>();
        baseColor = unitRenderer.material.color;
        healthBar = GetComponent<UnitHealthBar>();

        SetPosition(x, z);
        ResetTurnState();

        if (healthBar != null)
        {
            healthBar.UpdateBar(hp, maxHp);
        }
    }

    public void SetPosition(int newX, int newZ)
    {
        x = newX;
        z = newZ;
        transform.position = new Vector3(x, 0.6f, z);
    }

    public bool TakeDamage(int damage)
    {
        hp -= damage;
        if (hp < 0) hp = 0;

        if (healthBar != null)
        {
            healthBar.UpdateBar(hp, maxHp);
        }

        return hp <= 0;
    }

    public void MarkAsActed()
    {
        hasMoved = true;
        hasActed = true;
        unitRenderer.material.color = baseColor * 0.45f;
    }

    public void ResetTurnState()
    {
        hasMoved = false;
        hasActed = false;
        if (unitRenderer != null)
        {
            unitRenderer.material.color = baseColor;
        }
    }
}
