using UnityEngine;

public class InteracaoAldeao : MonoBehaviour
{

    public GameObject promptInteracao;

    public Transform player;

    Animator anim;

    public float velocidadeRotacao = 5f;

    private bool playerPerto = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        if (promptInteracao != null) {
            promptInteracao.SetActive(false);
        } 
    }

        private void OnTriggerEnter(Collider outro)
        {
            if (outro.CompareTag("Player")) {
                playerPerto = true;
                player = outro.transform;
                if (promptInteracao != null) {
                    promptInteracao.SetActive(true);
                }
                Debug.Log("Player entrou na área do NPC.");
                anim.SetBool("isPlayer", true);
            }
        }

    private void OnTriggerExit(Collider outro) {
        if (outro.CompareTag("Player")) {
            playerPerto = false;
            player = null;
            if (promptInteracao != null) {
                promptInteracao.SetActive(false);
            }
            Debug.Log("Player saiu da área do NPC.");
            anim.SetBool("isPlayer", false);
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (playerPerto && player != null) {
            Vector3 direcao = player.position - transform.position;
            direcao.y = 0f; // Manter a rotação apenas no plano horizontal
            if (direcao != Vector3.zero) {
                Quaternion targetRotation = Quaternion.LookRotation(direcao);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * velocidadeRotacao);
            }
        }
    }
}
