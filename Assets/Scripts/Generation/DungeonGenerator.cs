using System;
using System.Collections.Generic;
using BSP;
using LL_Unity_Utils.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Generation
{
    public class DungeonGenerator : MonoBehaviour
    {
        [Header("General Settings")]
        [SerializeField] int seed;
        [SerializeField] bool rerollSeed;
        
        [Header("Grid Settings")]
        [SerializeField] int gridWidth;
        [SerializeField] int gridHeight;
        [SerializeField] GameObject floorTile;
        [SerializeField] GameObject wallTile;

        [Header("BSP-Region Settings")]
        [SerializeField] int minRegionSize;
        [SerializeField] int maxRegionSize;
        [SerializeField] float splitPercentage;
        
        ObjectGrid<ETileType> mainGrid;
        List<Rect> regionList = new();
        
        void Start()
        {
            if (rerollSeed) seed = DateTime.Now.Millisecond * DateTime.Now.Second + DateTime.Today.Day * DateTime.Today.Minute;
            Random.InitState(seed);
            var regionCreator = new BSPRegionCreator(minRegionSize, maxRegionSize, splitPercentage);
            mainGrid = new ObjectGrid<ETileType>(gridWidth, gridHeight, 1f, new Vector2(0,0));
            InitGrid();
            
            var rootSubDungeon = new SubDungeon(new Rect(0, 0, gridWidth, gridHeight));
            regionCreator.CreateRegions(rootSubDungeon);
            regionList = regionCreator.CollectRegions(rootSubDungeon);
            
            //Agent Creation Example
            //var randomWalkAgent = new [SubType]Agent(mainGrid);
            
            InstantiateTiles();
            
        }

        void InitGrid()
        {
            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    mainGrid.SetValue(x,y, ETileType.Wall);
                }
            }
        }

        void InstantiateTiles()
        {
            if (wallTile == null || floorTile == null)
            {
                Debug.Log("Wall or Floor tile is missing in the inspector! Please fix!");
                return;
            }
            for (int y = 0; y < gridHeight; y++)
            {
                for (int x = 0; x < gridWidth; x++)
                {
                    var value = mainGrid.GetValue(x, y);
                    switch (value)
                    {
                        case ETileType.Wall:
                            Instantiate(wallTile, new Vector3(x, y, 0f), Quaternion.identity);
                            break;
                        case ETileType.Floor:
                            Instantiate(floorTile, new Vector3(x, y, 0f), Quaternion.identity);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }
            }
        }
        

        void OnDrawGizmos()
        {
            if (regionList == null || regionList.Count == 0) return;
            Gizmos.color = Color.lightGreen; 
            foreach (var rect in regionList)
            {
                DrawRect(rect);
            }
        }

        void DrawRect(Rect _rect)
        {
            Gizmos.DrawWireCube(new Vector3(_rect.center.x, _rect.center.y, 0f), new Vector3(_rect.size.x, _rect.size.y, 0f));
        }
    }
}