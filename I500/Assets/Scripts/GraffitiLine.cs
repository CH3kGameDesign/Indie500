using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GraffitiLine : MonoBehaviour
{
    public GraffitiPoint[] points;
    public GameObject[] enabledObjects;
    public GameObject[] disabledObjects;
    public UnityEvent UE_OnFinish;
    public float F_inputTimer = 1f;
    public float F_upDistance = 1f;
    public AnimCurve AC_upCurve;
    public AnimCurve AC_downCurve;
    private List<Coroutine> moveRoutine = new List<Coroutine>();
    public void PlayerInteract(PlayerController _player, int _num = 0)
    {
        bool _ascending = _num <= (points.Length / 2);
        _player.Graffiti_Start(this, GenerateButtons(), _ascending);
    }

    public int[] GenerateButtons()
    {
        int[] _buttons = new int[points.Length];
        for (int i = 0; i < _buttons.Length; i++)
        {
            if (points[i].B_canInteract.value == true)
                _buttons[i] = Random.Range(0, 5);
            else
                _buttons[i] = -1;
        }
        return _buttons;
    }

    public void OnSuccess(int _num)
    {
        if (enabledObjects.Length > _num)
            if (enabledObjects[_num] != null)
                enabledObjects[_num].SetActive(false);
        if (disabledObjects.Length > _num)
            if (disabledObjects[_num] != null)
                disabledObjects[_num].SetActive(true);
        points[_num].OnSuccess();
    }

    public void ResetGraffiti_Delay(float _delay = 1)
    {
        Invoke(nameof(ResetGraffiti), _delay);
    }
    public void ResetGraffiti()
    {
        foreach (var item in enabledObjects)
            if (item != null)
                item.SetActive(true);
        foreach (var item in disabledObjects)
            if (item != null)
                item.SetActive(false);
        foreach (var item in points)
            item.Reset();
    }

    public void MoveStart(int _num)
    {
        foreach (var item in moveRoutine)
            StopCoroutine(item);
        moveRoutine.Clear();
        moveRoutine.Add(StartCoroutine(MoveAnimation(enabledObjects[_num].transform, 0f)));
        for (int i = 1; _num + i < enabledObjects.Length; i++)
            moveRoutine.Add(StartCoroutine(MoveAnimation(enabledObjects[_num + i].transform, 0.05f * (i + 1))));
        for (int i = 1; _num - i >= 0; i++)
            moveRoutine.Add(StartCoroutine(MoveAnimation(enabledObjects[_num - i].transform, 0.05f * (i + 1))));
    }

    IEnumerator MoveAnimation(Transform _transform, float _delay)
    {
        yield return new WaitForSeconds(_delay);
        float _timer = 0;
        Vector3 _localPos = _transform.localPosition;
        //Move Up
        while (_timer < 1)
        {
            _timer += Time.deltaTime / 0.2f;
            _transform.localPosition = Vector3.Lerp(_localPos, new Vector3(0, F_upDistance, 0), AC_upCurve.Evaluate(_timer));
            yield return new WaitForEndOfFrame();
        }
        _timer = 0;
        //Move Down
        while (_timer < 1)
        {
            _timer += Time.deltaTime / (F_inputTimer - 0.2f);
            _transform.localPosition = Vector3.Lerp(new Vector3(0, F_upDistance, 0), Vector3.zero, AC_downCurve.Evaluate(_timer));
            yield return new WaitForEndOfFrame();
        }
    }
}
