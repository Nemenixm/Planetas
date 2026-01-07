using UnityEngine;

public class orbitaLuna : MonoBehaviour
{
    public Transform tierra;             
    public float velocidad_orbita= 10f;    
    public Vector3 orbitaAxis = Vector3.up; 
    public float rotacion_propia = 50f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Hace girar el planeta alrededor del Sol
        transform.RotateAround(tierra.position, orbitaAxis, velocidad_orbita * Time.deltaTime);
        // Rotación sobre sí mismo
        transform.Rotate(Vector3.up, rotacion_propia * Time.deltaTime);
    }
}
