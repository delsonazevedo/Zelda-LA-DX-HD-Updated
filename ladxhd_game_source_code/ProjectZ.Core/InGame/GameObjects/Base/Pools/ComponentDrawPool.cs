using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ProjectZ.InGame.GameObjects.Base.Components;

namespace ProjectZ.InGame.GameObjects.Base.Pools
{
    class ComponentDrawPool
    {
        // this sorting stuff is probably unnecessary if most objects are not using transparency between 0-1
        public class DrawTile
        {
            public List<DrawComponent> DrawComponents = new List<DrawComponent>();
            public float DrawPosition;
            public int DrawIndex;
        }

        public List<DrawComponent> NoneTiledObjects = new List<DrawComponent>();
        public DrawTile[,] ComponentTiles;

        public readonly int TileWidth;
        public readonly int TileHeight;

        private int _noneTiledIndex;

        public ComponentDrawPool(int width, int height, int tileWidth, int tileHeight)
        {
            if (width <= 0)
                width = 1;
            if (height <= 0)
                height = 1;

            var tWidth = width * 16;
            var tHeight = height * 16;

            TileWidth = tileWidth;
            TileHeight = tileHeight;

            ComponentTiles = new DrawTile[
                (int)Math.Ceiling(tWidth / (float)TileWidth),
                (int)Math.Ceiling(tHeight / (float)TileHeight)];

            for (var y = 0; y < ComponentTiles.GetLength(1); y++)
                for (var x = 0; x < ComponentTiles.GetLength(0); x++)
                {
                    try { ComponentTiles.SetValue(new DrawTile(), x, y); } catch { break; }
                }
        }

        public void AddEntity(GameObject gameObject)
        {
            if (gameObject.EntityPosition == null)
            {
                NoneTiledObjects.Add(gameObject.Components[DrawComponent.Index] as DrawComponent);
                return;
            }

            var left = (int)((gameObject.EntityPosition.X + gameObject.EntitySize.X) / TileWidth);
            var right = (int)((gameObject.EntityPosition.X + gameObject.EntitySize.X + gameObject.EntitySize.Width) / TileWidth);

            var top = (int)((gameObject.EntityPosition.Y + gameObject.EntitySize.Y) / TileHeight);
            var bottom = (int)((gameObject.EntityPosition.Y + gameObject.EntitySize.Y + gameObject.EntitySize.Height) / TileHeight);

            left = MathHelper.Clamp(left, 0, ComponentTiles.GetLength(0) - 1);
            right = MathHelper.Clamp(right, 0, ComponentTiles.GetLength(0) - 1);
            top = MathHelper.Clamp(top, 0, ComponentTiles.GetLength(1) - 1);
            bottom = MathHelper.Clamp(bottom, 0, ComponentTiles.GetLength(1) - 1);

            for (var y = top; y <= bottom; y++)
                for (var x = left; x <= right; x++)
                {
                    try { ((DrawTile)ComponentTiles.GetValue(x, y)).DrawComponents.Add(gameObject.Components[DrawComponent.Index] as DrawComponent); } catch { }
                }

            // update tile placement after the entity changes its position
            gameObject.EntityPosition.AddPositionListener(typeof(ComponentPool), position => UpdatePartition(gameObject));
        }

        public void RemoveEntity(GameObject gameObject)
        {
            if (gameObject.EntityPosition == null)
            {
                NoneTiledObjects.Remove(gameObject.Components[DrawComponent.Index] as DrawComponent);
                return;
            }

            gameObject.EntityPosition.PositionChangedDict.Remove(typeof(ComponentPool));

            var left = (int)((gameObject.EntityPosition.X + gameObject.EntitySize.X) / TileWidth);
            var right = (int)((gameObject.EntityPosition.X + gameObject.EntitySize.X + gameObject.EntitySize.Width) / TileWidth);

            var top = (int)((gameObject.EntityPosition.Y + gameObject.EntitySize.Y) / TileHeight);
            var bottom = (int)((gameObject.EntityPosition.Y + gameObject.EntitySize.Y + gameObject.EntitySize.Height) / TileHeight);

            left = MathHelper.Clamp(left, 0, ComponentTiles.GetLength(0) - 1);
            right = MathHelper.Clamp(right, 0, ComponentTiles.GetLength(0) - 1);
            top = MathHelper.Clamp(top, 0, ComponentTiles.GetLength(1) - 1);
            bottom = MathHelper.Clamp(bottom, 0, ComponentTiles.GetLength(1) - 1);

            for (var y = top; y <= bottom; y++)
                for (var x = left; x <= right; x++)
                {
                    try { ((DrawTile)ComponentTiles.GetValue(x, y)).DrawComponents.Remove(gameObject.Components[DrawComponent.Index] as DrawComponent); } catch { }
                }
        }

        private void UpdatePartition(GameObject gameObject)
        {
            var left = (int)((gameObject.EntityPosition.LastPosition.X + gameObject.EntitySize.X) / TileWidth);
            var right = (int)((gameObject.EntityPosition.LastPosition.X + gameObject.EntitySize.X + gameObject.EntitySize.Width) / TileWidth);

            var top = (int)((gameObject.EntityPosition.LastPosition.Y + gameObject.EntitySize.Y) / TileHeight);
            var bottom = (int)((gameObject.EntityPosition.LastPosition.Y + gameObject.EntitySize.Y + gameObject.EntitySize.Height) / TileHeight);

            left = MathHelper.Clamp(left, 0, ComponentTiles.GetLength(0) - 1);
            right = MathHelper.Clamp(right, 0, ComponentTiles.GetLength(0) - 1);
            top = MathHelper.Clamp(top, 0, ComponentTiles.GetLength(1) - 1);
            bottom = MathHelper.Clamp(bottom, 0, ComponentTiles.GetLength(1) - 1);

            var leftNew = (int)((gameObject.EntityPosition.X + gameObject.EntitySize.X) / TileWidth);
            var rightNew = (int)((gameObject.EntityPosition.X + gameObject.EntitySize.X + gameObject.EntitySize.Width) / TileWidth);

            var topNew = (int)((gameObject.EntityPosition.Y + gameObject.EntitySize.Y) / TileHeight);
            var bottomNew = (int)((gameObject.EntityPosition.Y + gameObject.EntitySize.Y + gameObject.EntitySize.Height) / TileHeight);

            leftNew = MathHelper.Clamp(leftNew, 0, ComponentTiles.GetLength(0) - 1);
            rightNew = MathHelper.Clamp(rightNew, 0, ComponentTiles.GetLength(0) - 1);
            topNew = MathHelper.Clamp(topNew, 0, ComponentTiles.GetLength(1) - 1);
            bottomNew = MathHelper.Clamp(bottomNew, 0, ComponentTiles.GetLength(1) - 1);

            // remove the entity at the old position
            for (var y = top; y <= bottom; y++)
                for (var x = left; x <= right; x++)
                {
                    if (!(leftNew <= x && x <= rightNew && topNew <= y && y <= bottomNew))
                    {
                        try { ((DrawTile)ComponentTiles.GetValue(x, y)).DrawComponents.Remove(gameObject.Components[DrawComponent.Index] as DrawComponent); } catch { }
                    }
                }

            // add the entity at the new position
            for (var y = topNew; y <= bottomNew; y++)
                for (var x = leftNew; x <= rightNew; x++)
                {
                    if (!(left <= x && x <= right && top <= y && y <= bottom))
                    {
                        try { ((DrawTile)ComponentTiles.GetValue(x, y)).DrawComponents.Add(gameObject.Components[DrawComponent.Index] as DrawComponent); } catch { }
                    }
                }
        }

        public void DrawPool(SpriteBatch spriteBatch, int posX, int posY, int width, int height, int startLayer, int endLayer)
        {
            var left = posX / TileWidth;
            var right = (posX + width + TileWidth - 1) / TileWidth;
            var top = posY / TileHeight;
            var bottom = (posY + height + TileHeight - 1) / TileHeight;

            left = MathHelper.Clamp(left, 0, ComponentTiles.GetLength(0) - 1);
            right = MathHelper.Clamp(right, 0, ComponentTiles.GetLength(0) - 1);
            top = MathHelper.Clamp(top, 0, ComponentTiles.GetLength(1) - 1);
            bottom = MathHelper.Clamp(bottom, 0, ComponentTiles.GetLength(1) - 1);

            // sort the tiles
            if (startLayer == 0)
            {
                NoneTiledObjects.Sort();
                _noneTiledIndex = 0;

                for (var y = top; y <= bottom; y++)
                    for (var x = left; x <= right; x++)
                    {
                        DrawTile tile = null;
                        try { tile = (DrawTile)ComponentTiles.GetValue(x, y); } catch { continue; }
                        tile.DrawIndex = 0;
                        tile.DrawComponents.Sort();
                    }
            }

            // draw from start to end layer
            for (var z = startLayer; z < endLayer; z++)
            {
                for (var y = top; y <= bottom; y++)
                    DrawTileRow(spriteBatch, z, y, left, right, top, bottom);

                for (; _noneTiledIndex < NoneTiledObjects.Count; _noneTiledIndex++)
                {
                    DrawComponent drawComponent = null;
                    try { drawComponent = NoneTiledObjects[_noneTiledIndex]; } catch { break; }
                    if (!drawComponent.IsActive)
                        continue;

                    if (drawComponent.Layer > z)
                        break;

                    drawComponent.Draw(spriteBatch);
                }
            }
        }

        private void DrawTileRow(SpriteBatch spriteBatch, int layer, int y, int left, int right, int top, int bottom)
        {
            var currentX = left;
            var finishedX = left;

            for (var x = left; x <= right; x++)
            {
                DrawTile tile = null;
                try { tile = (DrawTile)ComponentTiles.GetValue(x, y); } catch { finishedX++; continue; }

                // finished drawing the tile?
                if (tile.DrawIndex == tile.DrawComponents.Count ||
                    tile.DrawComponents[tile.DrawIndex].Layer > layer)
                {
                    tile.DrawPosition = float.MaxValue;
                    finishedX++;
                }
                else
                    tile.DrawPosition =
                        tile.DrawComponents[tile.DrawIndex].Position.Y;
            }

            while (finishedX <= right)
            {
                DrawTile currentTile = null;
                try { currentTile = (DrawTile)ComponentTiles.GetValue(currentX, y); } catch { currentX++; if (currentX > right) currentX = left; continue; }

                // skip tile if it is already drawn
                if (currentTile.DrawPosition == float.MaxValue)
                {
                    currentX++;
                    if (currentX > right)
                        currentX = left;

                    continue;
                }

                while (currentTile.DrawPosition < float.MaxValue)
                {
                    // TODO_Opt: this does only support components that are not split over more than one tile to the left or right of the Position.X tile
                    // tile on the left needs to be drawn first?
                    if (left <= currentX - 1)
                    {
                        try 
                        { 
                            if (((DrawTile)ComponentTiles.GetValue(currentX - 1, y)).DrawPosition < currentTile.DrawPosition) 
                            { 
                                currentX--; 
                                break; 
                            } 
                        } catch { }
                    }
                    // does the tile on the right need to be drawn first?
                    if (currentX + 1 <= right)
                    {
                        try 
                        { 
                            if (currentTile.DrawPosition > ((DrawTile)ComponentTiles.GetValue(currentX + 1, y)).DrawPosition) 
                            { 
                                currentX++; 
                                break; 
                            } 
                        } catch { }
                    }

                    // draw the object
                    var drawComponent = currentTile.DrawComponents[currentTile.DrawIndex];
                    var posX = (int)(drawComponent.Position.X / TileWidth);
                    var posY = (int)(drawComponent.Position.Y / TileHeight);
                    // make sure to only draw the component only one time
                    if (drawComponent.Owner.IsActive &&
                        (posX == currentX || posX < left && currentX == left || right < posX && currentX == right) &&
                          (posY == y || posY < top && y == top || bottom < posY && y == bottom))
                    {
                        drawComponent.Draw(spriteBatch);
                    }

                    currentTile.DrawIndex++;

                    // all objects in the tile are drawn?
                    if (currentTile.DrawIndex == currentTile.DrawComponents.Count ||
                        currentTile.DrawComponents[currentTile.DrawIndex].Layer > layer)
                    {
                        finishedX++;
                        currentTile.DrawPosition = float.MaxValue;
                        continue;
                    }

                    // update the draw position of the tile
                    currentTile.DrawPosition =
                        currentTile.DrawComponents[currentTile.DrawIndex].Position.Y;
                }
            }
        }
    }
}
