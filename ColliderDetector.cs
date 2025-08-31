using UnityEngine;
using UnityEngine.Events;

public class ColliderDetector : MonoBehaviour
{
    public bool isTriggered;
    public string TheLayerName;
    public Collider2D Collider;
    public UnityEvent OnCollision;
    public UnityEvent OnNotCollision;

    void Start()
    {
        Collider2D Collider = GetComponent<Collider2D>();
    }
    void Update()
    {
        if(isTriggered)
        {
            OnCollision.Invoke();
        }
        else
        {
            OnNotCollision.Invoke();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(LayerMask.LayerToName(collision.gameObject.layer) == TheLayerName)
        {
            isTriggered = true;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(LayerMask.LayerToName(collision.gameObject.layer) == TheLayerName)
        {
            isTriggered = false;
        }
    }
}
