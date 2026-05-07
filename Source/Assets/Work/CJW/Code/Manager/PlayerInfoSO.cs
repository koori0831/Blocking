using System;
using UnityEngine;

namespace Work.CJW.Code.Manager
{
    [CreateAssetMenu(fileName = "SO", menuName = "SO/Player/InfoData", order = 0)]
    public class PlayerInfoSO : ScriptableObject
    {
        /// <summary>
        ///  T1 == 전,T2 ==후
        /// </summary>
        public Action<float, float> OnHpValueChange;
        public int startHp;

        private int _hp;
        public int Hp
        {
            get => _hp;
            set
            {
                OnHpValueChange?.Invoke(_hp,value);
                _hp = value;
            }
        }
        
        /// <summary>
        ///  T1 == 전,T2 ==후
        /// </summary>
        public Action<float, float> OnMoneyValueChange;
        public int startMoney;

        private int _money;
        public int Money
        {
            get => _money;
            set
            {
                OnMoneyValueChange?.Invoke(_money,value);
                _money = value;
            }
        }

        public void Init()
        {
            Hp = startHp;
            Money = startMoney;
        }
    }
}
