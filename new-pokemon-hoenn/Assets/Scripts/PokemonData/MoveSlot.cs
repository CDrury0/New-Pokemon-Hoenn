using System;
using UnityEngine;

[System.Serializable]
public class MoveSlot {
    private const int MAGIC_PP_NUMERATOR = 8;
    private const int MAGIC_PP_DENOMINATOR = 5;

    [SerializeField] GameObject _move;
    public GameObject Move { get => _move; }
    [SerializeField] int _currentPP;
    public int CurrentPP {
        get => _currentPP;
        set => _currentPP = Math.Clamp(value, 0, _maxPP);
    }
    [SerializeField] int _maxPP;
    public int MaxPP { get => _maxPP; }

    public MoveSlot(GameObject move) {
        _move = move;
        AutoFillPP();
    }

    /// <summary>
    /// For use when loading move slots from static sources
    /// </summary>
    public MoveSlot(GameObject move, int maxPP) {
        _move = move;
        _maxPP = maxPP;
        _currentPP = maxPP;
    }

    public int GetMaxBoostedPP() {
        return _move.GetComponent<MoveData>().maxPP * MAGIC_PP_NUMERATOR / MAGIC_PP_DENOMINATOR;
    }

    public bool CanRaiseMaxPP() {
        return _maxPP < GetMaxBoostedPP();
    }

    public void RaiseMaxPP(int intervals) {
        int amountAdded = _move.GetComponent<MoveData>().maxPP * intervals / MAGIC_PP_DENOMINATOR;
        _maxPP = Math.Min(_maxPP + amountAdded, GetMaxBoostedPP());
        CurrentPP += amountAdded;
    }

    public void RestorePP() {
        CurrentPP = MaxPP;
    }

    public void AutoFillPP() {
        _maxPP = _move.GetComponent<MoveData>().maxPP;
        _currentPP = _maxPP;
    }
}
