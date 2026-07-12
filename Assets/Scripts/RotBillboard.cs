using System;
using UnityEngine;

public class RotBillboard : MonoBehaviour
{
   
    private void LateUpdate()
    {
        Vector3 normalized = new Vector3(UnityEngine.Random.Range(-100f, 100f), UnityEngine.Random.Range(-100f, 100f), UnityEngine.Random.Range(-167f, 136f)).normalized;
        base.transform.LookAt(base.transform.position + normalized);
    }
}
