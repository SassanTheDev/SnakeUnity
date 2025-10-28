using UnityEngine;

public class Food : MonoBehaviour
{
    public BoxCollider2D grid_area;

    private void Start()
    {
        setPosition();
    }
    private void setPosition()
    {
        Bounds bounds = this.grid_area.bounds;
        float x = Mathf.Round(Random.Range(bounds.min.x, bounds.max.x));
        float y = Mathf.Round(Random.Range(bounds.min.y, bounds.max.y));
        this.transform.position = new Vector3(x, y, 0.0f);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Snake")
        {
            setPosition();
        }
    }
}
