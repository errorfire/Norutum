using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{
    public GameObject ScreenEnd;
    public int MenuScene;
    public string CompareTag = "Player";
    private void OnTriggerEnter(Collider colision)
    {
        if (colision.transform.CompareTag(CompareTag)) { }
        ScreenEnd.SetActive(true);
        Invoke("Menu", 2f);
    }
    public void Menu()
    {
        SceneManager.LoadScene(MenuScene);
    }
}
