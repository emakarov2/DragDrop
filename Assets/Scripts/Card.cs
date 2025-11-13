using UnityEngine;

public class Card : MonoBehaviour
{
    private Collider2D _colider;
    private Vector3 _startDragposition;

    private void Start()
    {
        _colider = GetComponent<Collider2D>();
    }

    private void OnMouseDown()
    {
        _startDragposition = transform.position;
        transform.position = GetMousePosition();
        Debug.Log($"MBDown");
    }

    private void OnMouseDrag()
    {
        transform.position = GetMousePosition();
        Debug.Log($"MBDrag");
    }

    private void OnMouseUp()
    {
        Debug.Log($"MBUp");
        _colider.enabled = false;
        Collider2D hitCollider = Physics2D.OverlapPoint(transform.position);
        _colider.enabled = true;

        if (hitCollider != null && hitCollider.TryGetComponent(out ICardDropArea cardDropArea))
        {
            cardDropArea.OnCardDrop(this);
        }
        else
        {
            transform.position = _startDragposition;
        }
    }

    private Vector3 GetMousePosition()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 0 - Camera.main.transform.position.z;
        Vector3 result = Camera.main.ScreenToWorldPoint(mousePosition);

        return result;
    }
}