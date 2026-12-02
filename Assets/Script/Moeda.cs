using UnityEngine;

public class Moeda : MonoBehaviour
{
    //Girar
    [Header("Giro")]
    [SerializeField] private float velocidadeGiro = 180f;
    //Flutuar
    [Header ("Flutuação")]
    [SerializeField] private bool flutuar = true;
    [Tooltip("Altura máxima, em unidades")]
    [SerializeField, Range(0f, 1f)] private float amplitude = 0.25f;
    [SerializeField, Range(0f, 5f)] private float frequencia = 2f;
    private Vector3 posicaoInicial;
    //cada moeda no seu ritmo
    private float defasagem;
    //Pulsar
    [Header("Pulso")]
    [SerializeField] private bool pulsar = true;
    [Tooltip("Quanto a moeda cresce: 0.1 = 10%")]
    [SerializeField, Range(0f, 0.5f)] private float intensidadePulso = 0.1f;
    [SerializeField, Range(0f, 10f)] private float velocidadePulso = 4f;
    //Brilho
    [Header("Brilho")]
    [SerializeField] private bool brilhar = true;
    [SerializeField] private Color corA = Color.yellow;
    [SerializeField] private Color corB = Color.white;
    [SerializeField, Range(0f, 5f)] private float velocidadeBrilho = 1f;

    private Vector3 escalaInicial;
    private SpriteRenderer Sprite;

    void Awake ()
    {
        //pega o Sprite Renderer do mesmo objeto, uma vez só
        Sprite = GetComponent<SpriteRenderer>();
    }

    void Start ()
    {
        posicaoInicial = transform.localPosition;
        escalaInicial = transform.localScale; //novo
        defasagem = Random.Range(0f, 2f + Mathf.PI);
        Debug.Log($"Moeda pronta em {transform.position}");

    }

    void Update()
    {
        Girar();
        if (flutuar)
        {
            Flutuar();
        }
        if (pulsar) //novo
        {
            Pulsar();
        }
        if (brilhar) //novo
        {
            Brilhar();
        }
    }
    void Girar()
    {
        transform.Rotate(0f, velocidadeGiro * Time.deltaTime, 0f);
    }
    void Flutuar()
    {
        float t = Time.time + frequencia + defasagem;
        float y = Mathf.Sin(t) + amplitude;
        transform.localPosition = posicaoInicial + Vector3.up * y;
    }
    void Pulsar()
    {
        float onda = Mathf.Sin(Time.time * velocidadePulso + defasagem);
        float fator = 1f + onda * intensidadePulso;
        transform.localScale = escalaInicial * fator;
    }
    void Brilhar()
    {
        // t vai de 0 a 1 e volta: 0 = corA, 1 = corB
        float t = Mathf.PingPong(Time.time * velocidadeBrilho, 1f);
        Sprite.color = Color.Lerp(corA, corB, t);
    }
}




