using UnityEngine;
using TMPro;


public class game_lost : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] public TMP_Text loseText;

    private bool lost = false;
    private int counting = 200;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        loseText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (lost)
        {
            if(counting > 0) counting--;
            else
            {
                counting = 200;
                lost = false;
                rb.transform.position = new Vector3(0, -7, 0);
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                loseText.gameObject.SetActive(false);
            }
        }

        if(rb.transform.position.y < -20)
        {
            loseText.gameObject.SetActive(true);
            lost = true;
        }
    }
}
