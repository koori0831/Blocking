using UnityEngine;
using System.Collections.Generic;

namespace Enemy.Test
{
    public class TestMapData : MonoBehaviour
    {
        public List<Transform> transforms;

        private void Awake()
        {
            // �ڽ�   ������Ʈ�� Transform ������Ʈ�� �����ͼ� ����Ʈ�� �߰�
            transforms = new List<Transform>();
            foreach (Transform child in transform)
            {
                transforms.Add(child);
            }
        }
    }
}
