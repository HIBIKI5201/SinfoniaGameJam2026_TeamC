using System;
using UnityEngine;

/// <summary>
/// 担当間のやり取りを仲介するイベント通知ハブ
/// ※受け取る側は OnEnable で += 登録、OnDisable で -= 解除を必ずセットで行うこと！
/// </summary>
public static class GameEvents
{
    // プレイヤーHP
    /// <summary>プレイヤーHPが変化したときの通知（現在HP, 最大HP）</summary>
    public static event Action<int, int> OnPlayerHpChanged;
    /// <summary>プレイヤーのHPが0以下になったときの通知</summary>
    public static event Action OnPlayerDead;

    // 弾・リロード・補充
    /// <summary>選択中の弾種が切り替わったときの通知（選択中の弾種）</summary>
    public static event Action<AmmoType> OnAmmoSelected;
    /// <summary>弾数が変化したときの通知（弾種, マガジン残弾, 予備残弾, 完全無限か, 予備無限か）</summary>
    public static event Action<AmmoType, int, int, bool, bool> OnAmmoCountChanged;
    /// <summary>リロード状態や進捗が変わったときの通知（弾種, リロード中か, 進捗0~1）</summary>
    public static event Action<AmmoType, bool, float> OnReloadStateChanged;
    /// <summary>ショップ購入などで弾が補充されたときの通知（補充する弾種, 増やす弾数）</summary>
    public static event Action<AmmoType, int> OnAmmoRefilled;

    // 収穫・お金
    /// <summary>作物が育ち切って自動収穫されたときの通知（獲得金額, 収穫したワールド座標）</summary>
    public static event Action<int, Vector3> OnCropHarvested;
    /// <summary>累計出荷額や所持金が変化したときの通知（累計出荷額, 所持金）</summary>
    public static event Action<int, int> OnMoneyChanged;

    // 周回・ショップ進行
    /// <summary>現在の周回数が変わったときの通知（現在周回, 最大周回数）</summary>
    public static event Action<int, int> OnLapChanged;
    /// <summary>プレイヤーがゴール地点に到達したときの通知</summary>
    public static event Action OnLapGoalReached;
    /// <summary>周回終了時の集計が完了したときの通知（終了した周回, 逃げられた害獣数, 被害畑数）</summary>
    public static event Action<int, int, int> OnLapSummaryReady;
    /// <summary>ショップ画面から「次の周へ」が押されたときの通知</summary>
    public static event Action OnNextLapRequested;

    // ポーズ
    /// <summary>Escポーズ画面の開閉状態が変わったときの通知（true=ポーズ中 / false=解除）</summary>
    public static event Action<bool> OnPauseMenuChanged;
    /// <summary>ポーズ画面の「再開」ボタンなどが押されたときの通知</summary>
    public static event Action OnPauseResumeRequested;

    // 発火用メソッド（鳴らす側はこちらを呼ぶ）
    /// <summary>
    /// プレイヤーのHPが変化した際に呼ぶデリゲート
    /// </summary>
    /// <param name="currentHp"></param>
    /// <param name="maxHp"></param>
    public static void RaisePlayerHpChanged(int currentHp, int maxHp)
        => OnPlayerHpChanged?.Invoke(currentHp, maxHp);
    /// <summary>
    /// プレイヤーのHPが0以下になった場合に呼ぶデリゲート
    /// </summary>
    public static void RaisePlayerDead()
        => OnPlayerDead?.Invoke();
    /// <summary>
    /// 選択中の弾種が変更された際に呼ぶデリゲート
    /// </summary>
    /// <param name="selected"></param>
    public static void RaiseAmmoSelected(AmmoType selected)
        => OnAmmoSelected?.Invoke(selected);
    /// <summary>
    /// 弾数が変化した際に呼ぶデリゲート
    /// </summary>
    /// <param name="type"></param>
    /// <param name="currentInMag"></param>
    /// <param name="reserveAmmo"></param>
    /// <param name="isInfiniteAmmo"></param>
    /// <param name="isInfiniteReserve"></param>
    public static void RaiseAmmoCountChanged(
        AmmoType type, int currentInMag, int reserveAmmo, bool isInfiniteAmmo, bool isInfiniteReserve)
        => OnAmmoCountChanged?.Invoke(type, currentInMag, reserveAmmo, isInfiniteAmmo, isInfiniteReserve);
    /// <summary>
    /// 弾をリロードしている場合に呼ぶデリゲート
    /// </summary>
    /// <param name="type"></param>
    /// <param name="isReloading"></param>
    /// <param name="progress"></param>
    public static void RaiseReloadStateChanged(AmmoType type, bool isReloading, float progress)
        => OnReloadStateChanged?.Invoke(type, isReloading, progress);
    /// <summary>
    /// 弾を増やすときに呼ぶデリゲート
    /// </summary>
    /// <param name="type"></param>
    /// <param name="amount"></param>
    public static void RaiseAmmoRefilled(AmmoType type, int amount)
        => OnAmmoRefilled?.Invoke(type, amount);
    /// <summary>
    /// プレイ中に作物が育ち切って自動収穫された瞬間に呼ぶデリゲート
    /// </summary>
    /// <param name="rewardAmount"></param>
    /// <param name="worldPos"></param>
    public static void RaiseCropHarvested(int rewardAmount, Vector3 worldPos)
        => OnCropHarvested?.Invoke(rewardAmount, worldPos);
    /// <summary>
    /// 所持金が変化した際に呼ぶデリゲート
    /// </summary>
    /// <param name="totalShipmentScore"></param>
    /// <param name="walletMoney"></param>
    public static void RaiseMoneyChanged(int totalShipmentScore, int walletMoney)
        => OnMoneyChanged?.Invoke(totalShipmentScore, walletMoney);
    /// <summary>
    /// 現在の周回と最大周回を呼ぶデリゲート
    /// </summary>
    /// <param name="currentLap"></param>
    /// <param name="maxLap"></param>
    public static void RaiseLapChanged(int currentLap, int maxLap)
        => OnLapChanged?.Invoke(currentLap, maxLap);
    /// <summary>
    /// 周回が終了した際に呼び出すデリゲート
    /// </summary>
    public static void RaiseLapGoalReached()
        => OnLapGoalReached?.Invoke();
    /// <summary>
    /// 終了した周回、逃げられた害獣数、被害畑数を呼ぶデリゲート
    /// </summary>
    /// <param name="lap"></param>
    /// <param name="escapedPests"></param>
    /// <param name="damagedPlots"></param>
    public static void RaiseLapSummaryReady(int lap, int escapedPests, int damagedPlots)
        => OnLapSummaryReady?.Invoke(lap, escapedPests, damagedPlots);
    /// <summary>
    /// 次の周回を呼び出すデリゲート
    /// </summary>
    public static void RaiseNextLapRequested()
        => OnNextLapRequested?.Invoke();
    /// <summary>
    /// Escポーズ画面の開閉状態が変わった際に呼ぶデリゲート
    /// </summary>
    /// <param name="isPaused"></param>
    public static void RaisePauseMenuChanged(bool isPaused)
        => OnPauseMenuChanged?.Invoke(isPaused);
    /// <summary>
    /// ポーズ画面から再開が押された際に呼ぶデリゲート
    /// </summary>
    public static void RaisePauseResumeRequested()
        => OnPauseResumeRequested?.Invoke();
}
