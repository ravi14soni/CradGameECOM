using UnityEngine;


public class RotateMe : MonoBehaviour
{
    [SerializeField]
    Transform myTransform;
    public float Speed;
    
    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    private void Update()
    {
        transform.Rotate(Vector3.back * Speed * Time.deltaTime);
    }
}
