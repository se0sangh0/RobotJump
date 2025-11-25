using UnityEngine;

public class bombController : MonoBehaviour
{
    // OnCollisionEnter2D에서는 이미 할당된 변수를 사용합니다.
    private void OnCollisionEnter2D(Collision2D col)
    {
        GameObject hp = GameObject.Find("HPControl");
        // 널 체크를 통해 객체가 할당되지 않은 경우를 방지
  

        if (col.gameObject.CompareTag("ROBOT"))
        { 
            hp.GetComponent<hpController>().HpControl();
        }
        
        Destroy(gameObject);
    }
}