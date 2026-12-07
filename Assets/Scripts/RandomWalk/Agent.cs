using System.Collections.Generic;
using Generation;
using LL_Unity_Utils.Generic;
using UnityEngine;

namespace RandomWalk
{
    public abstract class Agent
    {
        public List<Vector2> visitedAreas;

        ObjectGrid<ETileType> grid;

        public Agent(ObjectGrid<ETileType> _grid)
        {
            grid = _grid;
        }
        
        public void StartMovement()
        {
            if(!CheckEndCondition()) Move();
        }
        
        protected virtual void ClearArea(Vector2 _position)
        {
            grid.SetValue(_position, ETileType.Floor);
        }

        protected abstract void Move();
        protected abstract bool CheckEndCondition();
    }
}