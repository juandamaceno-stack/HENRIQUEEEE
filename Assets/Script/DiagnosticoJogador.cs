using UnityEngine;
using UnityEngine.InputSystem;
public class DiagnosticoJogador : MonoBehaviour
{
[SerializeField] private Color corAlerta = Color.red;
[SerializeField] private Color corBase;
private int contador = 1;
private Vector2 inicioDafase;
private SpriteRenderer sr;

    void Awake()
    {
    sr = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        corBase = sr.color;
        inicioDafase = transform.localPosition;
    }
    void Update()
    {
        
        if(Keyboard.current.cKey.wasPressedThisFrame)
        {
            if(contador==1)
            {
                sr.color = corAlerta;
                contador = 2; 
            }
            else if(contador==2)
            {
                sr.color = corBase;
                contador=1;
            }
         
 
        }
        if(Keyboard.current.pKey.wasPressedThisFrame)
        {
            Debug.Log($"Posição:{transform.position}");
        }
        if(Keyboard.current.rKey.wasPressedThisFrame)
        {
           transform.localPosition = inicioDafase;
        }
    }
}
