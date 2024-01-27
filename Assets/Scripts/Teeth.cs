using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TeethStateType
{
    Good,
    Bad,
}

public enum TeethColorType
{
    White,
    Golden,
}

public class Teeth : MonoBehaviour
{

    private GameObject good;
    private GameObject bad;
    private TeethStateType state;
    private TeethColorType color;
    private Coroutine hideCoroutine;

    public TeethStateType TeethState { get { return state; } }
    public TeethColorType TeethColor { get { return color; } }

    // Start is called before the first frame update
    void Start()
    {
        good = transform.Find("good").gameObject;
        bad = transform.Find("bad").gameObject;
    }

    public void ChangeState(TeethStateType state, bool isImmediate = false)
    {
        this.state = state;

        if(hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        if(state == TeethStateType.Good)
        {
            bad.gameObject.SetActive(false);
            good.gameObject.SetActive(true);
        }
        else
        {
            good.gameObject.SetActive(false);
            if (isImmediate)
            {
                bad.gameObject.SetActive(false);
            }
            else
            {
                bad.gameObject.SetActive(true);
                hideCoroutine = StartCoroutine(HideCoroutine());
            }
        }
    }

    IEnumerator HideCoroutine()
    {
        yield return new WaitForSeconds(2f);
        bad.gameObject.SetActive(false);
        good.gameObject.SetActive(false);
    }

    public void SetColor(TeethColorType color)
    {
        this.color = color;
        var render = good.GetComponent<SpriteRenderer>();
        if(color == TeethColorType.Golden)
            render.color = Color.yellow;
        else
            render.color = Color.white;
    }
}
