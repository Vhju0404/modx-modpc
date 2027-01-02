// MobileTileBatcher — MOD X - H TEAM (ModX_Game).
// Gộp toàn bộ ô bản đồ (TileMap.imgTile[0]) trên Android/iOS (!Main.isPC) vào 1 lần vẽ GL.TRIANGLES duy nhất
// thay vì 90–140 lời gọi Graphics.DrawTexture rời mỗi frame, giảm gần một nửa tải UnityGfxDeviceWorker.
using UnityEngine;

public static class MobileTileBatcher
{
    private static Material s_tileMat;
    private static bool s_matChecked;

    private static Material GetTileMaterial()
    {
        if (!s_matChecked)
        {
            s_matChecked = true;
            try
            {
                Shader sh = Resources.Load<Shader>("Shaders/ModX_MobileTile") ?? Shader.Find("Custom/ModX_MobileTile");
                if (sh != null && sh.isSupported)
                {
                    s_tileMat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave };
                }
            }
            catch
            {
                s_tileMat = null;
            }
        }
        return s_tileMat;
    }

    private static bool IsClipFullScreenOrOff(mGraphics g)
    {
        if (!g.isClip) return true;
        int cx = g.clipX + (g.isTranslate ? g.clipTX : 0);
        int cy = g.clipY + (g.isTranslate ? g.clipTY : 0);
        return cx <= 0 && cy <= 0 && cx + g.clipW >= Screen.width && cy + g.clipH >= Screen.height;
    }

    private static void EmitTileQuad(
        int tileIdx, float dstX, float dstY, float tilePx,
        float texW, float texH, float scrW, float scrH)
    {
        if (tileIdx < 0) return;
        if (dstX + tilePx <= 0f || dstX >= scrW || dstY + tilePx <= 0f || dstY >= scrH) return;
        float srcY = tileIdx * tilePx;
        if (srcY + tilePx > texH + 0.5f) return;

        float x0 = dstX;
        float y0 = dstY;
        float x1 = dstX + tilePx;
        float y1 = dstY + tilePx;

        float u0 = 0f;
        float u1 = tilePx / texW;
        float vTop = (texH - srcY) / texH;
        float vBot = (texH - srcY - tilePx) / texH;

        GL.TexCoord2(u0, vTop); GL.Vertex3(x0, y0, 0f);
        GL.TexCoord2(u1, vTop); GL.Vertex3(x1, y0, 0f);
        GL.TexCoord2(u1, vBot); GL.Vertex3(x1, y1, 0f);

        GL.TexCoord2(u0, vTop); GL.Vertex3(x0, y0, 0f);
        GL.TexCoord2(u1, vBot); GL.Vertex3(x1, y1, 0f);
        GL.TexCoord2(u0, vBot); GL.Vertex3(x0, y1, 0f);
    }

    // Trả về true nếu đã vẽ gọn toàn bộ TileMap.PaintBackground bằng 1 batch GL; false thì fallback luồng cũ.
    public static bool TryPaintTilemapBatched(mGraphics g)
    {
        if (Main.isPC || g == null) return false;
        if (Event.current == null || Event.current.type != EventType.Repaint) return false;
        if (TileMap.imgTile == null || TileMap.imgTile.Length != 1) return false;
        Image atlas = TileMap.imgTile[0];
        if (atlas == null || atlas.texture == null) return false;
        if (TileMap.intArray_npl == null || TileMap.size <= 0) return false;
        if (!IsClipFullScreenOrOff(g)) return false;

        Material mat = GetTileMaterial();
        if (mat == null) return false;

        Texture2D tex = atlas.texture;
        float texW = tex.width;
        float texH = tex.height;
        int z = mGraphics.zoomLevel > 0 ? mGraphics.zoomLevel : 1;
        float tilePx = TileMap.size * z;
        if (texW < tilePx || texH < tilePx) return false;

        float tx = g.isTranslate ? g.translateX : 0f;
        float ty = g.isTranslate ? g.translateY : 0f;
        float scrW = Screen.width;
        float scrH = Screen.height;

        // Pass 1: Toàn bộ tile tĩnh từ imgTile[0] trong 1 lệnh GL.TRIANGLES duy nhất
        mat.mainTexture = tex;
        mat.SetPass(0);
        GL.PushMatrix();
        GL.LoadPixelMatrix(0f, scrW, scrH, 0f);
        GL.Begin(GL.TRIANGLES);
        GL.Color(Color.white);

        int[] mapData = TileMap.intArray_npl;
        int mapDataLen = mapData.Length;
        int mapW = TileMap.mapTileWidth;
        int size = TileMap.size;
        bool hasWaterAnim = false;

        for (int x = GameScr.camTileX; x < GameScr.camTileEndX; x++)
        {
            if (x <= 0 || x >= mapW - 1) continue;
            for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++)
            {
                int cellIdx = mapW * y + x;
                if (cellIdx < 0 || cellIdx >= mapDataLen) continue;
                int idx = mapData[cellIdx] - 1;
                int tile = TileMap.getTileType(x, y);
                if ((tile & 0x100) != 0) continue;
                if ((tile & 0x20) != 0 || (sbyte)tile < 0)
                {
                    hasWaterAnim = true;
                    continue;
                }
                if (TileMap.tileSetId == 0xd && idx != -1) continue;
                if (idx == -1) continue;

                if (TileMap.tileSetId == 2 && (tile & 0x200) != 0)
                {
                    float wx = size * x * z + tx;
                    float wy = size * y * z + ty;
                    EmitTileQuad(idx, wx, wy, tilePx, texW, texH, scrW, scrH);
                    EmitTileQuad(idx, wx, wy + z, tilePx, texW, texH, scrW, scrH);
                }

                if ((tile & 0x10) != 0)
                {
                    int tileScreenX = size * x - GameScr.camX;
                    int parallaxX = tileScreenX - GameScr.halfScreenWidth;
                    int parallaxScaledX = ((size - 2) * parallaxX) / size;
                    int parallaxDrawX = parallaxScaledX + GameScr.halfScreenWidth;
                    float px = (parallaxDrawX + GameScr.camX) * z + tx;
                    float py = size * y * z + ty;
                    EmitTileQuad(idx, px, py, tilePx, texW, texH, scrW, scrH);
                    continue;
                }

                float dx = size * x * z + tx;
                float dy = size * y * z + ty;
                if ((tile & 0x200) == 0)
                {
                    EmitTileQuad(idx, dx, dy, tilePx, texW, texH, scrW, scrH);
                }
                else
                {
                    EmitTileQuad(idx, dx, dy, tilePx, texW, texH, scrW, scrH);
                    EmitTileQuad(idx, dx, dy + z, tilePx, texW, texH, scrW, scrH);
                }
            }
        }

        if (GameScr.camX < 0x18)
        {
            for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++)
            {
                int cellIdx = mapW * y + 1;
                if (cellIdx < 0 || cellIdx >= mapDataLen) continue;
                int idx = mapData[cellIdx] - 1;
                if (idx != -1)
                {
                    EmitTileQuad(idx, tx, size * y * z + ty, tilePx, texW, texH, scrW, scrH);
                }
            }
        }

        if (GameScr.camX > GameScr.camMaxX)
        {
            int lastX = mapW - 1;
            for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++)
            {
                int cellIdx = mapW * y + mapW - 2;
                if (cellIdx < 0 || cellIdx >= mapDataLen) continue;
                int idx = mapData[cellIdx] - 1;
                if (idx != -1)
                {
                    EmitTileQuad(idx, size * lastX * z + tx, size * y * z + ty, tilePx, texW, texH, scrW, scrH);
                }
            }
        }

        GL.End();
        GL.PopMatrix();

        // Pass 2 (hiếm): Chỉ vẽ lại các ô nước/dung nham động nếu map có
        if (hasWaterAnim)
        {
            int waterFrameY = ((GameCanvas.gameTick % 8) >> 1) * 0x18;
            for (int x = GameScr.camTileX; x < GameScr.camTileEndX; x++)
            {
                if (x <= 0 || x >= mapW - 1) continue;
                for (int y = GameScr.camTileY; y < GameScr.camTileEndY; y++)
                {
                    int tile = TileMap.getTileType(x, y);
                    if ((tile & 0x100) != 0) continue;
                    if ((tile & 0x20) != 0)
                    {
                        g.DrawImageClipFlipped(TileMap.image_npq, 0, waterFrameY, 0x18, 0x18, 0, size * x, size * y, 0);
                    }
                    else if ((sbyte)tile < 0)
                    {
                        g.DrawImageClipFlipped(TileMap.image_npr, 0, waterFrameY, 0x18, 0x18, 0, size * x, size * y, 0);
                    }
                }
            }
        }

        return true;
    }
}
