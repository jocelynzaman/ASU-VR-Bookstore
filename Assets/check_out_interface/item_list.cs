using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class item_list : MonoBehaviour
{



    [SerializeField]
    private GameObject item_row = null;
    private int numberOfItems = 0;  
    private float totalCost = 0;

    private items_script items_script;

    //public GameObject item_script_obj;
    
    private List<ItemObject> newItem;

    

    // Start is called before the first frame update
    void Start()
    {
       
        newItem = new List<ItemObject>();
        items_script = item_row.GetComponent<items_script>();


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void addItem(GameObject item)
    {
        //*****update later so that each product has an itemID*****
        //check another item of the same itemID is already in cart
        bool itemFound = false;
        for(int i = 0; i < newItem.Count; i++)
        {
            if(newItem[i] != null)
            {
                //**this is the part where we need to check for unique item ID instead of name
                if (newItem[i].GetName() == item.name)
                {
                    newItem[i].IncrementAmount(1);
                    itemFound = true;
                    totalCost = totalCost + newItem[i].GetPrice();
                    //update amount 
                    items_script.itemAmount.text = newItem[i].GetAmount().ToString();

                    Debug.Log("dup item: " + item.name);
                }
            }
            
            
            
        }
        if(itemFound == false)
        {
            //ItemObject temp = new ItemObject(item.name,"aaa1", "first item",  500.00f, 1);
            //get item object
            ItemObject temp = item.GetComponent<ObjectController>().GetItemObject();
            newItem.Add(temp);
            numberOfItems += 1;

            //set name
            items_script.itemName.text = temp.GetName();
            //set price
            items_script.itemPrice.text = temp.GetPrice().ToString();
            //set amount 
            items_script.itemAmount.text = temp.GetAmount().ToString();
            Debug.Log("new item: " + temp.GetName());

            //create new item row
            Instantiate(item_row, transform);

            //update total cost
        }

        
        
    }

    public void removeItem()
    {
        

    }

    private void updateTotalCost(float price)
    {
        totalCost += price;
    }

    void updateList()
    {
        
    }


}
