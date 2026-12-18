using UnityEngine;

public class OnOffPlayer : MonoBehaviour
{
    [SerializeField] private GameObject player;

    public void OffPlayer()
    {
        player.SetActive(false);
    }
}
