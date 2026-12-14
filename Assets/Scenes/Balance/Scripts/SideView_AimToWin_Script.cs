using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SideView_AimToWin_Script : MonoBehaviour
{
    public static SideView_AimToWin_Script Instance;

    [SerializeField] private Sprite Unactive_Sprite;
    [SerializeField] private Sprite Active_Sprite;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float ShotDuration = 0.5f;


    Coroutine routine;


    private void Awake()
    {
        Instance = this;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ShotPressed()
    {
        routine = StartCoroutine(_ShotRoutine());
    }
    
    IEnumerator _ShotRoutine()
    {
        spriteRenderer.sprite = Active_Sprite;

        yield return new WaitForSeconds(ShotDuration);

        spriteRenderer.sprite = Unactive_Sprite;

        yield return new WaitForSeconds(0f);
    }


}
