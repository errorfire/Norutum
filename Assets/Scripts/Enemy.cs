using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    public string CompareTag = "Player";
    public GameObject ScreenEnd;
    public int MenuScene;
    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag(CompareTag)) { }
        ScreenEnd.SetActive(true);
        Invoke("Menu", 2f);
    }
    protected virtual void OnCollect()
    {
        Debug.Log("Player morto");
        Player.instance.Kill();
    }
    private void Menu()
    {
        SceneManager.LoadScene(MenuScene);
    }
}
