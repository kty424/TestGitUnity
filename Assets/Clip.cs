using UnityEngine;

public class Clip : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created



    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Shader.SetGlobalVector("_GlobalTargetPos", gameObject.transform.position);
        Shader.SetGlobalFloat("_GlobalRadius", gameObject.transform.localScale.x);
    }
}
