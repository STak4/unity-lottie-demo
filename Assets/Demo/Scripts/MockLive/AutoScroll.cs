using UnityEngine;
using UnityEngine.UI;

public class AutoScroll : MonoBehaviour
{
    public enum Direction
    {
        Top,
        Bottom
    }
    
    public Direction direction = Direction.Bottom;
    [SerializeField] private ScrollRect scrollRect;

    // Update is called once per frame
    void Update()
    {
        ScrollToDirection(direction);
    }

    public void ScrollToDirection(Direction dir)
    {
        if(scrollRect == null) return;
        
        // レイアウト更新を強制
        Canvas.ForceUpdateCanvases();

        // 一番下へ（デフォルトの ScrollRect は 1 = 上, 0 = 下）
        scrollRect.verticalNormalizedPosition = dir == Direction.Bottom ? 0f : 1f;

        // // 念のため再度更新
        // Canvas.ForceUpdateCanvases();
    }
}
