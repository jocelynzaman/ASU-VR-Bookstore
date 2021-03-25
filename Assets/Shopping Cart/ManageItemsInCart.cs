using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManageItemsInCart : MonoBehaviour
{
/*    Collider[] inCart;*/
    public GameObject cart;
    public Collider[] inCart;
    public GameObject item_list_obj;
    private item_list item_list_script;

    
    void CountObj(Vector3 center, float radius)
    {
        inCart = Physics.OverlapSphere(center, radius);
        foreach (var hitCollider in inCart)
        {
            if (hitCollider.tag == "TestObj")
            {
                Debug.Log(hitCollider.name);

                item_list_script.GetComponent<item_list>().addItem(hitCollider.gameObject);
            }
        }

    }


    // Start is called before the first frame update
    void Start()
    {
        item_list_script= item_list_obj.GetComponent<item_list>();

    }

    // Update is called once per frame
    void Update()
    {
        //CountObj(cart.transform.position, 1f);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "TestObj")
        {
            if(other.gameObject == null)
            {
                Debug.Log("other.gameObject is null reference");
            }
            if (item_list_script.GetComponent<item_list>() == null)
            {
                Debug.Log("item_list_script.GetComponent<item_list>() is null reference");
            }
            Debug.Log(other.gameObject.name);

            //Debug.Log("item scropt: " + item_list);
            item_list_script.GetComponent<item_list>().addItem(other.gameObject);
        }
    }
}
