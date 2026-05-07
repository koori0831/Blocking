using System;
using UnityEngine;

namespace Work.CJW.Code.Manager
{
    public class PlayerInfoMono : MonoBehaviour
    {
        [SerializeField] private PlayerInfoSO playerInfo;

        private void Awake()
        {
            playerInfo.Init();
        }
    }
}
