using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataMemberRoom : MonoBehaviour
{
    public Transform[] SetParent;
    public Animator animator;
    void Start()
    {
        animator.GetComponent<Animator>();      
    }

    public void SetParentPos(int index) {
        if (index == 0) { this.transform.SetParent(SetParent[1].transform); }
        else if (index == 1) { StartCoroutine(SetParentCoroutine());}
    }
    IEnumerator SetParentCoroutine()
    {
        yield return new WaitForSeconds(1);
        this.transform.SetParent(SetParent[0].transform);
    }
}
