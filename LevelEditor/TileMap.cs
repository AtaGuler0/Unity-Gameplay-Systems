using System.Collections.Generic;

namespace Gameplay
{
    public sealed class TileMap
    {
        private readonly int[,] tiles;
        private readonly Stack<(int x, int y, int value)> edits = new Stack<(int, int, int)>();
        public TileMap(int width, int height) => tiles = new int[width, height];
        public int this[int x, int y] => tiles[x,y];
        public void Paint(int x, int y, int value)
        {
            if (tiles[x,y] == value) return;
            edits.Push((x,y,tiles[x,y]));
            tiles[x,y] = value;
        }
        public bool Undo()
        {
            if (edits.Count == 0) return false;
            var edit = edits.Pop();
            tiles[edit.x,edit.y] = edit.value;
            return true;
        }
    }
}
