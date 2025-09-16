using UnityEngine;
using TMPro; // TextMeshProの名前空間をインポート

public class KeyPad : MonoBehaviour
{
    public TextMeshProUGUI textDisplay; // TextMeshProUGUIのテキストコンポーネントへの参照

    void Update()
    {
        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key))
            {
                textDisplay.text = "Key Pressed: " + key.ToString(); // キーの名前を表示
                break; // 複数のキーが同時に押された場合、最初のキーのみを表示
            }
        }
    }
}