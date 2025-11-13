using UnityEngine;

public class RightCardDropArea : MonoBehaviour, ICardDropArea
{
    [SerializeField] private GameObject _objectToSpawn;

    public void OnCardDrop(Card card)
    {
        Destroy(card.gameObject);
        Instantiate(_objectToSpawn, transform.position, transform.rotation);
    }
}
