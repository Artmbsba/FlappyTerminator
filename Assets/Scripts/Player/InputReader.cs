using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    [SerializeField] private KeyCode _jumpKey = KeyCode.Space;
    [SerializeField] private KeyCode _shotKey = KeyCode.F;

    public event Action ClickedJump;
    public event Action ClickedShot;

    private void Update()
    {
        if (Input.GetKeyDown(_jumpKey))
            ClickedJump?.Invoke();

        if (Input.GetKeyDown(_shotKey))
            ClickedShot?.Invoke();
    }
}