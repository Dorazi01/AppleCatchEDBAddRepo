using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class Dropper : MonoBehaviour
{

    
    
    public List<GameObject> dropItemList = new List<GameObject>();
    public List<GameObject> transformList = new List<GameObject>();

    int j = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;

        StartCoroutine(DropItemsSequentially());
    }

    // Update is called once per frame
    private IEnumerator DropItemsSequentially()
{
    for (int i = 0; i < transformList.Count; i++)
    {
        if (transformList[i] != null)
        {
            // 1. 아이템 생성 및 기타 로직
            GameObject dropitem = Instantiate(dropItemList[j], transformList[i].transform.position, Quaternion.identity);
            
            // 기존 MyCoroutine()이 dropitem과 관련 없는 단순한 루틴이라면 삭제하고,
            // 만약 dropitem의 애니메이션 등을 위한 것이라면 StartCoroutine(MyCoroutine(dropitem)); 등으로 수정해야 합니다.
            // StartCoroutine(MyCoroutine()); 
            
            j++;
            if (j >= dropItemList.Count)
            {
                j = 0;
            }
            
            // 2. **1초 동안 실행을 멈추고 대기 (핵심)**
            yield return new WaitForSeconds(1f); 


            
        }

        
    }
    StartCoroutine(DropItemsSequentially());
}
}



