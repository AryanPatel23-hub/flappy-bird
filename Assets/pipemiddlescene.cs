using UnityEngine;

public class pipemiddlescene : MonoBehaviour
{
    public logicscript logic;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<logicscript>();
    }


    void Update()
    {
    
    }
    private void OnTriggerEnter2D(Collider2D collison)
    {
        if(collison.gameObject.layer == 3)
        {
            logic.addscore(1);
        }
    }
}
