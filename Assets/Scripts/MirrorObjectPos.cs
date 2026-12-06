using System;
using Unity.VisualScripting;
using UnityEngine;

public class MirrorObjectPos : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private Transform object_To_Mirror;

    [Header("Settings")]
    [SerializeField] public Vector3 offset;
    void Update()
    {
        transform.position = object_To_Mirror.position + offset;
    }
}
