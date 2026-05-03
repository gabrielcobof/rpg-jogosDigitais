using UnityEngine;

public class InteracaoPlayer : MonoBehaviour
{
    public AldeaoDialogo atualNPC;


    private void OnTriggerEnter(Collider outro)
    {
        AldeaoDialogo npc = outro.GetComponent<AldeaoDialogo>();
        if (npc != null) {
            atualNPC = npc;
        }

    }

    private void OnTriggerExit(Collider outro)
    {
        AldeaoDialogo npc = outro.GetComponent<AldeaoDialogo>();
        if (npc != null && npc == atualNPC) {
            atualNPC = null;
        }
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
