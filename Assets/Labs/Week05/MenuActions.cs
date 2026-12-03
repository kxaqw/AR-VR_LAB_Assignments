using UnityEngine;
using UnityEngine.SceneManagement;
 
public class MenuActions : MonoBehaviour
{
    public Renderer targetRenderer;
    public GameObject spawnPrefab;
    public Transform spawnPoint;
 
    public void ChangeColor()
    {
        if (targetRenderer != null)
        {
            targetRenderer.material.color = Random.ColorHSV();
        }
    }
 
    public void SpawnObject()
    {
        if (spawnPrefab != null && spawnPoint != null)
        {
            Instantiate(spawnPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
 
    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
