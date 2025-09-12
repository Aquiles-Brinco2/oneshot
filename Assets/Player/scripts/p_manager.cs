using UnityEngine;
using Alteruna;

[RequireComponent(typeof(Alteruna.Avatar))]
public class PlayerLocalSetup : MonoBehaviour
{
    Alteruna.Avatar avatar;

    void Awake() => avatar = GetComponent<Alteruna.Avatar>();

    void Start()
    {
        bool isLocal = avatar != null && avatar.IsPossessor;
        if (isLocal)
        {
            var listener = GetComponentInChildren<AudioListener>(true);
            if (listener != null)
                listener.enabled = isLocal;
        }

    }
}
