using UnityEngine;

public class CirnoMode : MonoBehaviour
{
    public Collider col;

    void Start()
    {
        if (
            PlayerPrefs.GetInt("TripleUnlocked", 0) == 1 &&
            PlayerPrefs.GetInt("MotorUnlocked", 0) == 1 &&
            PlayerPrefs.GetInt("HardSecond", 0) == 1 &&
            PlayerPrefs.GetInt("HardUnlocked", 0) == 1
        )
        {
            col.isTrigger = true;
        }
        else
        {
            col.isTrigger = false;
        }
    }
}