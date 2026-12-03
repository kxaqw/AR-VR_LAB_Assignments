using UnityEngine;
 
public class InteractionFeedback : MonoBehaviour
{
    private Renderer rend;
    private Color baseColor;
 
    void Start()
    {
        rend = GetComponent<Renderer>();
        baseColor = rend.material.color;
    }
 
    // Hovering = the interactor is pointing at / near this object,
    // but has not selected (grabbed/clicked) it yet.
    public void OnHoverStart()
    {
        rend.material.color = Color.yellow;
    }
 
    public void OnHoverEnd()
    {
        rend.material.color = baseColor;
    }
 
    // Selecting = the interactor has actually grabbed or clicked it.
    public void OnSelected()
    {
        rend.material.color = Color.cyan;
        Debug.Log(gameObject.name + " was selected.");
    }
 
    public void OnDeselected()
    {
        rend.material.color = baseColor;
    }
}
