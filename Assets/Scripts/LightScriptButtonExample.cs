using System.Collections.Generic;
using UnityEngine;

public class LightScriptButtonExample : MonoBehaviour
{
    [SerializeField] private List<Color> colors = new List<Color>();
    [SerializeField] private Light light;
    
    public void RandomizeLights()
    {
        Debug.Log("Randomizing lights");
        int max = colors.Count;
        
        light.color = colors[Random.Range(0, max)];
    }
}
