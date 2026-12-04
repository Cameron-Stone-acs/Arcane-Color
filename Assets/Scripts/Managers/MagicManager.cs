using UnityEngine;

public class MagicManager : MonoBehaviour
{
    public Color currentColor = Color.red;
    public Material currentColorMaterial;

    void Update()
    {
        currentColorMaterial.color = currentColor;
    }

    void setColor(Color color) { currentColor = color; }
}
