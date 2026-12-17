/// <summary>
/// 畑1マスの成長段階
/// </summary>
public enum CropStage
{
    Empty,      // 何もない
    Seeded,     // 種まき済み
    Sprout,     // 芽が出た
    Growing,    // 育っている（次で収穫）
    Harvested   // 収穫済み
}
