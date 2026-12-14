using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string CompareTag = "Player";
    public GameObject ScreenEnd;
    public int MenuScene;
    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag(CompareTag)) { }
        Player.instance.Kill();
    }
}
