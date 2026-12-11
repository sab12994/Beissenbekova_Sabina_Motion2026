using Unity.VisualScripting;
using UnityEngine;

public class physicsMechanicPrefabBomb : MonoBehaviour
{
    public Collision2D bc;
    public GameObject player; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bc = player.GetComponent<Collision2D>();

        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == bc)
        {
            Destroy(gameObject);
        }
    }
}
