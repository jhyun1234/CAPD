using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Unity 메뉴 Tools > Generate Rule Tiles 를 실행하면
/// Kenmi 16x16 팩의 Grass / Water 타일셋으로 Rule Tile 에셋을 자동 생성합니다.
/// </summary>
public static class RuleTileGenerator
{
    const string TILE_ROOT = "Assets/Kenmi/Cute Fantasy RPG - 16x16 top down pixel art asset pack/Sprites/Tiles";
    const string OUTPUT    = "Assets/TileMap";

    // ────────────────────────── 이웃 인덱스 (m_NeighborPositions 기본 순서) ──────────────────────────
    // 0:(-1, 1)=TL  1:(0, 1)=T   2:(1, 1)=TR
    // 3:(-1, 0)=L               4:(1, 0)=R
    // 5:(-1,-1)=BL  6:(0,-1)=B  7:(1,-1)=BR
    const int TL=0, T=1, TR=2, L=3, R=4, BL=5, B=6, BR=7;

    const int THIS     = 1; // 같은 타일이 있어야 함
    const int NOT_THIS = 2; // 같은 타일이 없어야 함

    // ───────────────────────────────────────────────────────────────────────────────────────────────

    [MenuItem("Tools/Generate Rule Tiles")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder(OUTPUT))
            AssetDatabase.CreateFolder("Assets", "TileMap");

        CreateWaterRuleTile("Water/Water_Tile_1.png", "Water_RuleTile");
        CreateGrassRuleTile();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[RuleTileGenerator] Rule Tile 생성 완료! Assets/TileMap 폴더를 확인하세요.");
    }

    // ═══════════════════════════════ WATER ═══════════════════════════════

    /// <summary>
    /// Water_Tile_1.png 는 표준 13타일 레이아웃입니다.
    ///
    /// 실제 스프라이트 배치 (Unity 좌표 기준, y=0이 하단):
    ///  y=64  _0(TL코너)  _1(상단)   _2(TR코너)
    ///  y=48  _3(좌측)    _4(중앙)   _5(우측)
    ///  y=32  _6(BL코너)  _7(하단)   _8(BR코너)
    ///  y=16  _9(내부TL)  _10(내부TR)
    ///  y= 0  _11(내부BL) _12(내부BR)
    /// </summary>
    static void CreateWaterRuleTile(string relativePath, string assetName)
    {
        string path = $"{TILE_ROOT}/{relativePath}";
        var rule = ScriptableObject.CreateInstance<RuleTile>();
        rule.name = assetName;

        // 기본 스프라이트 = 중앙(_4, 사방이 막힌 경우)
        rule.m_DefaultSprite    = LoadSprite(path, "Water_Tile_1_4");
        rule.m_DefaultColliderType = Tile.ColliderType.None;
        rule.m_TilingRules      = new List<RuleTile.TilingRule>();

        int id = 0;

        // ── 내부 코너 4개 (모든 직교 이웃이 있지만 대각선 하나가 비어있음) ──
        // 규칙이 더 구체적이므로 먼저 등록해야 함

        // 내부 TL 코너: 좌상단 대각선만 없음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_9"), ++id,
            (TL, NOT_THIS), (T, THIS), (L, THIS), (R, THIS), (B, THIS));

        // 내부 TR 코너: 우상단 대각선만 없음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_10"), ++id,
            (TR, NOT_THIS), (T, THIS), (L, THIS), (R, THIS), (B, THIS));

        // 내부 BL 코너: 좌하단 대각선만 없음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_11"), ++id,
            (BL, NOT_THIS), (T, THIS), (L, THIS), (R, THIS), (B, THIS));

        // 내부 BR 코너: 우하단 대각선만 없음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_12"), ++id,
            (BR, NOT_THIS), (T, THIS), (L, THIS), (R, THIS), (B, THIS));

        // ── 4방향 가장자리 (직교 이웃 하나가 없음) ──

        // 상단 가장자리: 위가 비어있음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_1"), ++id,
            (T, NOT_THIS), (L, THIS), (R, THIS), (B, THIS));

        // 하단 가장자리: 아래가 비어있음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_7"), ++id,
            (B, NOT_THIS), (L, THIS), (R, THIS), (T, THIS));

        // 좌측 가장자리: 왼쪽이 비어있음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_3"), ++id,
            (L, NOT_THIS), (T, THIS), (R, THIS), (B, THIS));

        // 우측 가장자리: 오른쪽이 비어있음
        AddRule(rule, LoadSprite(path, "Water_Tile_1_5"), ++id,
            (R, NOT_THIS), (T, THIS), (L, THIS), (B, THIS));

        // ── 4방향 외부 코너 (직교 이웃 두 개가 없음) ──

        // 좌상단 외부코너
        AddRule(rule, LoadSprite(path, "Water_Tile_1_0"), ++id,
            (T, NOT_THIS), (L, NOT_THIS), (R, THIS), (B, THIS));

        // 우상단 외부코너
        AddRule(rule, LoadSprite(path, "Water_Tile_1_2"), ++id,
            (T, NOT_THIS), (R, NOT_THIS), (L, THIS), (B, THIS));

        // 좌하단 외부코너
        AddRule(rule, LoadSprite(path, "Water_Tile_1_6"), ++id,
            (B, NOT_THIS), (L, NOT_THIS), (T, THIS), (R, THIS));

        // 우하단 외부코너
        AddRule(rule, LoadSprite(path, "Water_Tile_1_8"), ++id,
            (B, NOT_THIS), (R, NOT_THIS), (T, THIS), (L, THIS));

        SaveAsset(rule, $"{OUTPUT}/{assetName}.asset");
    }

    // ═══════════════════════════════ GRASS ═══════════════════════════════

    /// <summary>
    /// Grass_Tiles_1~4 에서 각각의 Rule Tile을 생성합니다.
    /// Grass_Tiles_N.png 는 8열 레이아웃이며:
    ///   행0(y=144): 상단 장식 타일들  → 상단 가장자리/코너 4개 사용
    ///   행1(y=128): 측면/하단 타일들  → 좌우 가장자리, 하단 코너
    ///   행2(y=112): 추가 변형        → 중앙으로 활용
    ///   Grass_N_Middle.png           → 기본(중앙) 스프라이트
    /// </summary>
    static void CreateGrassRuleTile()
    {
        for (int i = 1; i <= 4; i++)
        {
            string sheetPath  = $"{TILE_ROOT}/Grass/Grass_Tiles_{i}.png";
            string middlePath = $"{TILE_ROOT}/Grass/Grass_{i}_Middle.png";
            string assetName  = $"Grass_{i}_RuleTile";

            var rule = ScriptableObject.CreateInstance<RuleTile>();
            rule.name = assetName;

            // 기본 스프라이트: Grass_N_Middle (단일 파일)
            rule.m_DefaultSprite       = LoadSingleSprite(middlePath);
            rule.m_DefaultColliderType = Tile.ColliderType.None;
            rule.m_TilingRules         = new List<RuleTile.TilingRule>();

            int id = 0;
            // Grass_Tiles_N 행0(y=144): 스프라이트 _0~_7
            // 가장자리/코너 타일 배치 (Kenmi 팩 기준 추정):
            //  _0=TL코너, _1=상단, _2=TR코너  (열 0~2)
            //  _5=BL코너, _6=하단, _7=BR코너  (열 5~7)
            // 행1(y=128): _8=좌측, _9=?, _10=우측 ...

            // 상단 가장자리
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_1"), ++id,
                (T, NOT_THIS), (L, THIS), (R, THIS), (B, THIS));

            // 하단 가장자리
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_6"), ++id,
                (B, NOT_THIS), (L, THIS), (R, THIS), (T, THIS));

            // 좌측 가장자리
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_3"), ++id,
                (L, NOT_THIS), (T, THIS), (R, THIS), (B, THIS));

            // 우측 가장자리
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_4"), ++id,
                (R, NOT_THIS), (T, THIS), (L, THIS), (B, THIS));

            // 좌상단 코너
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_0"), ++id,
                (T, NOT_THIS), (L, NOT_THIS), (R, THIS), (B, THIS));

            // 우상단 코너
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_2"), ++id,
                (T, NOT_THIS), (R, NOT_THIS), (L, THIS), (B, THIS));

            // 좌하단 코너
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_5"), ++id,
                (B, NOT_THIS), (L, NOT_THIS), (T, THIS), (R, THIS));

            // 우하단 코너
            AddRule(rule, LoadSprite(sheetPath, $"Grass_Tiles_{i}_7"), ++id,
                (B, NOT_THIS), (R, NOT_THIS), (T, THIS), (L, THIS));

            SaveAsset(rule, $"{OUTPUT}/{assetName}.asset");
        }
    }

    // ═══════════════════════════════ 헬퍼 ═══════════════════════════════

    /// <summary>
    /// 규칙 하나를 RuleTile에 추가합니다.
    /// conditions 는 (이웃인덱스, 값) 튜플의 배열입니다.
    /// </summary>
    static void AddRule(RuleTile tile, Sprite sprite, int id,
        params (int idx, int val)[] conditions)
    {
        var tr = new RuleTile.TilingRule
        {
            m_Id           = id,
            m_Sprites      = new[] { sprite },
            m_ColliderType = Tile.ColliderType.None,
        };

        // m_NeighborPositions 의 기본값(8방향)을 그대로 사용
        // m_Neighbors 는 포함된 위치 수만큼 값 세팅, 나머지는 DontCare(0)
        tr.m_Neighbors         = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0 };
        tr.m_NeighborPositions = new List<Vector3Int>
        {
            new Vector3Int(-1, 1, 0), new Vector3Int(0, 1, 0), new Vector3Int(1, 1, 0),
            new Vector3Int(-1, 0, 0),                          new Vector3Int(1, 0, 0),
            new Vector3Int(-1,-1, 0), new Vector3Int(0,-1, 0), new Vector3Int(1,-1, 0),
        };

        foreach (var (idx, val) in conditions)
            tr.m_Neighbors[idx] = val;

        tile.m_TilingRules.Add(tr);
    }

    /// <summary>
    /// 스프라이트 시트에서 이름으로 서브스프라이트를 로드합니다.
    /// </summary>
    static Sprite LoadSprite(string path, string name)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (var a in assets)
            if (a is Sprite s && s.name == name)
                return s;

        Debug.LogWarning($"[RuleTileGenerator] 스프라이트를 찾을 수 없음: {name} in {path}");
        return null;
    }

    /// <summary>
    /// 단일 PNG 파일에서 첫 번째 Sprite를 로드합니다.
    /// </summary>
    static Sprite LoadSingleSprite(string path)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (var a in assets)
            if (a is Sprite s)
                return s;

        Debug.LogWarning($"[RuleTileGenerator] 스프라이트 파일 없음: {path}");
        return null;
    }

    static void SaveAsset(Object asset, string path)
    {
        var existing = AssetDatabase.LoadAssetAtPath<RuleTile>(path);
        if (existing != null)
            AssetDatabase.DeleteAsset(path);

        AssetDatabase.CreateAsset(asset, path);
        Debug.Log($"[RuleTileGenerator] 생성됨: {path}");
    }
}
