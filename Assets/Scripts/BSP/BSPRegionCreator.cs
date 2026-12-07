using System.Collections.Generic;
using BSP;
using UnityEngine;

public class BSPRegionCreator
{
    readonly int minRegionSize;
    readonly int maxRegionSize;
    readonly float splitPercentage;

    readonly List<Rect> regionList = new();
    
    public BSPRegionCreator(int _minRegionSize, int _maxRegionSize, float _splitPercentage)
    {
        minRegionSize = _minRegionSize;
        maxRegionSize = _maxRegionSize;
        splitPercentage = _splitPercentage;
    }
    
    public void CreateRegions(SubDungeon _subDungeon)
    {
        if (_subDungeon.IsLeaf())
        {
            if (_subDungeon.Rect.width > maxRegionSize || _subDungeon.Rect.height > maxRegionSize || Random.Range(0f, 1f) > splitPercentage)
            {
                if (_subDungeon.Split(minRegionSize))
                {
                    Debug.Log($"Split sub-dungeon {_subDungeon} in {_subDungeon.Left.DebugId}: {_subDungeon.Left.Rect} and into {_subDungeon.Right.DebugId}: {_subDungeon.Right.Rect}");
                    CreateRegions(_subDungeon.Left);
                    CreateRegions(_subDungeon.Right);
                }
            }
        }
    }

    public List<Rect> CollectRegions(SubDungeon _subDungeon)
    {
        if (_subDungeon.IsLeaf())
        {
            regionList.Add(_subDungeon.Rect);
        }
        else
        {
            CollectRegions(_subDungeon.Left);
            CollectRegions(_subDungeon.Right);
        }

        return regionList;
    }
    
}
