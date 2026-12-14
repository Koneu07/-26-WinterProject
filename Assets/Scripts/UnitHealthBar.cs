using UnityEngine;
using UnityEngine.Rendering;

public class UnitHealthBar : MonoBehaviour
{
    public float heightOffset = 0.85f;
    public float barWidth = 0.8f;
    public float barHeight = 0.12f;

    private GameObject barRoot;
    private Transform fillBar;
    private Renderer fillRenderer;

    void Awake()
    {
        EnsureCreated();
    }

    void EnsureCreated()
    {
        if (barRoot != null) return;

        barRoot = new GameObject($"{gameObject.name}_HPBar");

        GameObject bgObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bgObj.name = "Background";
        bgObj.transform.SetParent(barRoot.transform);
        bgObj.transform.localPosition = new Vector3(0f, 0f, 0.02f);
        bgObj.transform.localScale = new Vector3(barWidth + 0.06f, barHeight + 0.04f, 0.02f);
        SetupBarObject(bgObj, new Color(0.15f, 0.15f, 0.15f));

        GameObject fillObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fillObj.name = "Fill";
        fillObj.transform.SetParent(barRoot.transform);
        fillObj.transform.localPosition = Vector3.zero;
        fillObj.transform.localScale = new Vector3(barWidth, barHeight, 0.02f);
        fillRenderer = SetupBarObject(fillObj, new Color(0.2f, 0.85f, 0.3f));
        fillBar = fillObj.transform;
    }

    Renderer SetupBarObject(GameObject obj, Color color)
    {
        Destroy(obj.GetComponent<Collider>());
        Renderer rend = obj.GetComponent<Renderer>();
        rend.material.color = color;
        rend.shadowCastingMode = ShadowCastingMode.Off;
        rend.receiveShadows = false;
        return rend;
    }

    public void UpdateBar(int currentHp, int maxHp)
    {
        EnsureCreated();
        
        float ratio = maxHp > 0 ? Mathf.Clamp01((float)currentHp / maxHp) : 0f;

        if (ratio <= 0f)
        {
            fillBar.gameObject.SetActive(false);
            return;
        }

        fillBar.gameObject.SetActive(true);

        float currentWidth = barWidth * ratio;
        fillBar.localScale = new Vector3(currentWidth, barHeight, 0.02f);
        fillBar.localPosition = new Vector3(-(barWidth - currentWidth) * 0.5f, 0f, 0f);

        if (ratio > 0.5f)
        {
            fillRenderer.material.color = new Color(0.2f, 0.85f, 0.3f);
        }
        else if (ratio > 0.25f)
        {
            fillRenderer.material.color = new Color(1f, 0.8f, 0.15f);
            
        }
        else 
        {
            fillRenderer.material.color = new Color(0.95f, 0.25f, 0.25f);
        }
    }

    void LateUpdate()
    {
        if (barRoot != null && Camera.main != null)
        {
            barRoot.transform.position = transform.position + new Vector3(0f, heightOffset, 0f);
            barRoot.transform.rotation = Camera.main.transform.rotation;
        }
    }
   
    void OnDestroy()
    {
        if (barRoot != null) 
        {
            Destroy(barRoot);
        }
    }
}
