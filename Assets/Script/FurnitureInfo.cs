using UnityEngine;

public class FurnitureInfo : MonoBehaviour
{
    public Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }
}
