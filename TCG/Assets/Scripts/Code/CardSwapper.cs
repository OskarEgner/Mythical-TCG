using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEditor;

public class CardSwapper : MonoBehaviour
{
    [SerializeField] GameObject _forceSwapper;

    TurnManager _turnManager;

    public List<GameObject> _activeChildren;
    public List<GameObject> _swapChildren;

    GameObject _activeObj;
    GameObject _swapObj;

    SlotManager _actSlot;
    SlotManager _swapSlot;

    int _actTempHealth;
    int _swapTempHealth;

    void Start()
    {
        _forceSwapper.SetActive(false);
        _turnManager = GetComponent<TurnManager>();
    }

    public void SwitchCreature(TMP_Dropdown d)
    {
        if (!_turnManager.isTurn || _turnManager.slots.Count() <= 0) return;
        if (_turnManager.slots[d.value]._creature == null) return;

        _activeObj = _turnManager.activeSlot.gameObject;
        _swapObj = _turnManager.slots[d.value].gameObject;

        _actSlot = _activeObj.GetComponent<SlotManager>();
        _swapSlot = _swapObj.GetComponent<SlotManager>();

        _actTempHealth = _turnManager.activeSlot._health;
        _swapTempHealth = _turnManager.slots[d.value]._health;

        GameObject _tempActive = GameObjectUtility.DuplicateGameObject(_activeObj);
        _tempActive.name = _activeObj.name;
        _tempActive.transform.SetParent(null);

        GameObject _tempSwap = GameObjectUtility.DuplicateGameObject(_swapObj);
        _tempSwap.name = _swapObj.name;
        _tempSwap.transform.SetParent(null);


        if (_tempSwap.GetComponent<SlotManager>()._creature == null) return;

        int i1 = _tempActive.transform.childCount;
        int i2 = _tempSwap.transform.childCount;

        int n1 = 0;
        int n2 = 0;

        while (n1 < i1)
        {
            _activeChildren.Add(_tempActive.transform.GetChild(n1).gameObject);

            n1++;
        }
        while (n2 < i2)
        {
            _swapChildren.Add(_tempSwap.transform.GetChild(n2).gameObject);

            n2++;
        }

        _turnManager.totalCreatures.Remove(_actSlot._creature.gameObject);
        _turnManager.totalCreatures.Remove(_swapSlot._creature.gameObject);

        foreach (Transform child in _activeObj.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in _swapObj.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (GameObject child in _activeChildren)
        {
            GameObject _newChild = Instantiate(child, _swapObj.transform);
            _newChild.name = child.name;
        }
        foreach (GameObject child in _swapChildren)
        {
            GameObject _newChild = Instantiate(child, _activeObj.transform);
            _newChild.name = child.name;
        }

        _activeChildren.Clear();
        _swapChildren.Clear();
        Destroy(_tempActive.gameObject);
        Destroy(_tempSwap.gameObject);

        _turnManager.SwitchTurn();

        Invoke(nameof(UpdateStats),0.1f);
    }
    public void ForceSwap()
    {
        _forceSwapper.SetActive(true);
    }
    public void Switch2(int d)
    {
        if (!_turnManager.isTurn || _turnManager.slots.Count() <= 0) return;
        if (_turnManager.slots[d]._creature == null) return;

        _activeObj = _turnManager.activeSlot.gameObject;
        _swapObj = _turnManager.slots[d].gameObject;

        _actSlot = _activeObj.GetComponent<SlotManager>();
        _swapSlot = _swapObj.GetComponent<SlotManager>();

        _actTempHealth = _turnManager.activeSlot._health;
        _swapTempHealth = _turnManager.slots[d]._health;

        GameObject _tempActive = GameObjectUtility.DuplicateGameObject(_activeObj);
        _tempActive.name = _activeObj.name;
        _tempActive.transform.SetParent(null);

        GameObject _tempSwap = GameObjectUtility.DuplicateGameObject(_swapObj);
        _tempSwap.name = _swapObj.name;
        _tempSwap.transform.SetParent(null);


        if (_tempSwap.GetComponent<SlotManager>()._creature == null) return;

        int i1 = _tempActive.transform.childCount;
        int i2 = _tempSwap.transform.childCount;

        int n1 = 0;
        int n2 = 0;

        while (n1 < i1)
        {
            _activeChildren.Add(_tempActive.transform.GetChild(n1).gameObject);

            n1++;
        }
        while (n2 < i2)
        {
            _swapChildren.Add(_tempSwap.transform.GetChild(n2).gameObject);

            n2++;
        }

        if (_actSlot._creature != null) _turnManager.totalCreatures.Remove(_actSlot._creature.gameObject);
        _turnManager.totalCreatures.Remove(_swapSlot._creature.gameObject);

        foreach (Transform child in _activeObj.transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in _swapObj.transform)
        {
            Destroy(child.gameObject);
        }

        foreach (GameObject child in _activeChildren)
        {
            GameObject _newChild = Instantiate(child, _swapObj.transform);
            _newChild.name = child.name;
        }
        foreach (GameObject child in _swapChildren)
        {
            GameObject _newChild = Instantiate(child, _activeObj.transform);
            _newChild.name = child.name;
        }

        _activeChildren.Clear();
        _swapChildren.Clear();
        Destroy(_tempActive.gameObject);
        Destroy(_tempSwap.gameObject);

        _forceSwapper.SetActive(false);

        Invoke(nameof(UpdateStats), 0.1f);
    }
    void UpdateStats()
    {
        _actSlot = _activeObj.GetComponent<SlotManager>();
        _swapSlot = _swapObj.GetComponent<SlotManager>();

        _turnManager.activeSlot._health = _swapTempHealth;
        _swapObj.GetComponent<SlotManager>()._health = _actTempHealth;

        _actSlot.updateCreature();
        _swapSlot.updateCreature();

        _turnManager.totalCreatures.Add(_actSlot._creature.gameObject);
        _turnManager.totalCreatures.Add(_swapSlot._creature.gameObject);
    }
}
