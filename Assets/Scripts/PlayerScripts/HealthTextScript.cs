using TMPro;
using UnityEngine;

public class HealthTextScript : MonoBehaviour
{
    Transform followTransform;
    Vector3 offset = new Vector3(0, -1.3f, 0f);
    [SerializeField] TextMeshPro textMesh;

    public void SetFollow(Transform transform) { followTransform = transform; }
    public void Destroy()
    {
        Destroy(gameObject);
    }

    public void SetOffset(Vector2 offset)
    {
        this.offset = offset;
    }

    public void UpdateText(int value)
    {
        textMesh.text = value.ToString();
    }

    void Update()
    {
        transform.position = followTransform.position + offset;
    }
}
