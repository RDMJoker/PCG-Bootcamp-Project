using System.ComponentModel;
using UnityEngine;

namespace BSP
{
    public class SubDungeon
    {
        public SubDungeon Left, Right;
        public Rect Rect;
        public Rect Room = new Rect(-1, -1, 0, 0);
        public readonly int DebugId;

        static int debugCounter = 0;

        public SubDungeon(Rect _mainRect)
        {
            Rect = _mainRect;
            DebugId = debugCounter;
            debugCounter++;
        }

        public bool IsLeaf()
        {
            return Left == null && Right == null;
        }

        public bool Split(int _minSize)
        {
            bool splitH;
            if (Rect.width / Rect.height >= 1.25f) splitH = false;
            else if (Rect.height / Rect.width >= 1.25f) splitH = true;
            else splitH = Random.Range(0f, 1f) > 0.5f;

            if (Mathf.Min(Rect.height, Rect.width) / 2 < _minSize)
            {
                Debug.Log($"Sub dungeon {DebugId} will be a leaf");
                return false;
            }

            if (splitH)
            {
                int split = Random.Range(_minSize, (int)(Rect.width - _minSize));
                Left = new SubDungeon(new Rect(Rect.x, Rect.y, Rect.width, split));
                Right = new SubDungeon(new Rect(Rect.x, Rect.y + split, Rect.width, Rect.height - split));
            }
            else
            {
                int split = Random.Range(_minSize, (int)(Rect.height - _minSize));
                Left = new SubDungeon (new Rect (Rect.x, Rect.y, split, Rect.height));
                Right = new SubDungeon (new Rect (Rect.x + split, Rect.y, Rect.width - split, Rect.height));
            }

            return true;
        }
    }
}