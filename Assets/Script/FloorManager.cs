using UnityEngine;                         // Unity 엔진 기능 사용
using UnityEngine.UI;                      // UI 관련 기능 (InputField 등) 사용
using Photon.Pun;                          // Photon 네트워크 기능 사용

// 이 스크립트는 바닥을 생성하고 크기를 조절하는 역할을 합니다.
// 사용자 입력에 따라 네트워크 상에 바닥을 만들고, 다른 사람과 동기화됩니다.
public class FloorManager : MonoBehaviour
{
    public InputField widthInput;          // 사용자로부터 바닥의 너비를 입력받는 필드
    public InputField lengthInput;         // 사용자로부터 바닥의 길이를 입력받는 필드
    public GameObject floorPrefab;         // 생성할 바닥 프리팹 (PhotonNetwork.Instantiate를 위해 Resources 폴더 안에 있어야 함)

    private GameObject currentFloor;       // 현재 생성되어 있는 바닥 오브젝트를 저장

    // 바닥을 생성하는 함수. 버튼 클릭 등에 연결됩니다.
    public void CreateFloor()
    {
        // 텍스트 입력을 실수(float) 값으로 변환
        if (float.TryParse(widthInput.text, out float width) && float.TryParse(lengthInput.text, out float length))
        {
            //  기존 바닥 전부 제거
            GameObject[] oldFloors = GameObject.FindGameObjectsWithTag("Floor");
            foreach (GameObject floor in oldFloors)
            {
                PhotonView view = floor.GetComponent<PhotonView>();
                if (view != null)
                {
                    view.RequestOwnership(); // 내 것이 아니라도 삭제 위해 소유권 요청
                    PhotonNetwork.Destroy(floor);
                }
            }

            //  기존 가구 전부 제거 (태그가 "Furniture"인 경우)
            GameObject[] oldFurnitures = GameObject.FindGameObjectsWithTag("Furniture");
            foreach (GameObject furniture in oldFurnitures)
            {
                PhotonView view = furniture.GetComponent<PhotonView>();
                if (view != null)
                {
                    view.RequestOwnership();
                    PhotonNetwork.Destroy(furniture);
                }
            }

            // 새로운 바닥 생성
            currentFloor = PhotonNetwork.Instantiate("FloorPrefab", Vector3.zero, Quaternion.identity);
            currentFloor.transform.localScale = new Vector3(width, 0.1f, length);
        }
        else
        {
            Debug.LogWarning("가로 또는 세로 입력값이 잘못되었습니다.");
        }
    }

    // 외부에서 현재 생성된 바닥 오브젝트를 가져오기 위한 함수
    public GameObject GetCurrentFloor()
    {
        return currentFloor; // 현재 바닥 반환 (없으면 null)
    }
}
