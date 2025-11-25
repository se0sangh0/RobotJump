using UnityEngine;

// 클래스 이름은 파일 이름과 같아야 하며, 일반적으로 PascalCase(CoinController)를 사용합니다.
public class coinController : MonoBehaviour
{
    // 다른 Collider가 이 오브젝트의 Trigger Collider 안으로 들어올 때 호출됩니다.
    // 이 기능이 작동하려면:
    // 1. 이 스크립트를 코인 프리팹/오브젝트에 연결하세요.
    // 2. 코인에 Collider 컴포넌트(예: Sphere Collider)를 추가하고 "Is Trigger"를 체크하세요.
    // 3. 로봇/플레이어 오브젝트에는 Collider와 Rigidbody 컴포넌트가 있어야 합니다.
    // 4. 로봇/플레이어 오브젝트의 태그(Tag)를 "Player"로 설정해야 합니다.
    private void OnTriggerEnter(Collider other)
    {
        // 충돌한 오브젝트의 태그가 "Player"인지 확인합니다.
        if (other.CompareTag("ROBOT"))
        {
            // 이 스크립트가 연결된 코인 오브젝트를 파괴합니다.
            Destroy(gameObject);
        }
    }
}
