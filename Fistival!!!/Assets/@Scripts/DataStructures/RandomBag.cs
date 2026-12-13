using System;
using System.Collections.Generic;
using System.Text;
using Utils;

namespace DataStructures
{
    public class RandomBag<T>
    {
        private List<int> _bag = new List<int>(4);
        private List<T> _items = new List<T>(4);
        private int _nowItemIdx=-1;
        public void ClearBag()
        {
            _nowItemIdx = -1;
            _bag.Clear();
        }
        public void Init()
        {
            _nowItemIdx = -1;
            _bag.Clear();
            _items.Clear();
        }
        public void RefreshBag()
        {
            _bag.Clear();
            for (int i = 0; i < _items.Count; i++)
            {
                _bag.Add(i);
            }
            RefillBag();
        }

        public void RefillBag()
        {
            _bag.Shuffle();
            _nowItemIdx = _bag.Count - 1;
        }

        public void AddPoolItem(T item)
        {
            _items.Add(item);
        }

        public T Pick()
        {
            if(_nowItemIdx < 0)
            {
                RefillBag();
            }

            if(_nowItemIdx < 0)
            {
                return default(T);
            }

            T item = _items[_bag[_nowItemIdx]];
            _nowItemIdx--;
            return item;
        }
    }
}
