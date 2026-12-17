using System.Collections;
using UnityEngine;

public class BadEndingReproduction : MonoBehaviour
{
    [SerializeField] private GameObject badEnding;
    public void Reproduction()
    {
        StartCoroutine("BadRepro");
    }
    IEnumerator BadRepro()
    {
        badEnding.SetActive(true);
        yield return new WaitForSeconds(3);
        badEnding.SetActive(false);
        StopCoroutine("BadRepro");
    }
}
