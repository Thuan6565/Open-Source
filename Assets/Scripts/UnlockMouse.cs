using UnityEngine;

public class UnlockMouse : MonoBehaviour
{
    public CursorControllerScript cursorController;

    void Start()
    {
        cursorController.UnlockCursor();
    }
}