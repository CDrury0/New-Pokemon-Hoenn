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
        set => Math.Clamp(value, 0, _maxPP);
    }
    [SerializeField] int _maxPP;
    public int MaxPP { get => _maxPP; }

    public MoveSlot(GameObject move) {
        _move = move;
        _maxPP = move.GetComponent<MoveData>()?.maxPP ?? 0;
        if(_maxPP == 0)
            Debug.LogWarning("Failed to get valid maxPP value for move: " + move.name);

        _currentPP = _maxPP;
    }

    /// <summary>
    /// For use when loading move slots from save file
    /// </summary>
    public MoveSlot(GameObject move, int currentPP, int maxPP) {
        _move = move;
        _maxPP = maxPP;
        _currentPP = currentPP;
    }

    public bool CanRaiseMaxPP() {
        return _maxPP < _move.GetComponent<MoveData>().maxPP * MAGIC_PP_NUMERATOR / MAGIC_PP_DENOMINATOR;
    }

    public void RaiseMaxPP(int intervals) {
        int amountAdded = _move.GetComponent<MoveData>().maxPP * intervals / MAGIC_PP_DENOMINATOR;
        _maxPP += amountAdded;
        CurrentPP += amountAdded;
    }

    public void RestorePP() {
        CurrentPP = MaxPP;
    }
}
