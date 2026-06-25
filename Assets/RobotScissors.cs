using UnityEngine;
using System.Collections; // コルーチンを使うために必要

public class RobotScissorController : MonoBehaviour
{
    [Header("【ハサミの設定】")]
    public Transform leftPart;
    public Transform rightPart;
    public float scissorOpenAngle = 30f;
    public float scissorCloseAngle = 0f;
    public float scissorSpeed = 15f; // ★1回押しでサクッと切るため、少し早めに設定
    public AudioSource scissorAudioSource;

    [Header("【ロボットアームの設定】")]
    public Transform targetJoint;
    public float armDefaultAngle = 0f;
    public float armActionAngle = 45f;
    public float armSpeed = 5f;

    [Header("【タイミングの設定】")]
    [Tooltip("Aキーを押してからアームが動くまでの待ち時間（秒）")]
    public float armDelayTime = 5.0f;
    [Tooltip("アームが動いた後、元に戻るまでの待機時間（秒）")]
    public float armKeepActionTime = 1.5f;

    [Header("【アームの音設定】")]
    public AudioSource armAudioSource;
    public AudioClip moveActionSound;
    public AudioClip moveReturnSound;

    // 現在の角度
    private float currentScissorAngle;
    private float currentArmAngle;

    // 目指す角度（プログラムが自動で切り替えます）
    private float targetScissorAngle;
    private float targetArmAngle;

    private Quaternion initialArmRotation;

    // 連打防止用のフラグ（動いている最中は次の入力を受け付けない）
    private bool isScissorMoving = false;
    private bool isArmMoving = false;

    // --- マウスドラッグ用の変数 ---
    private Vector3 screenPoint;
    private Vector3 offset;

    void Start()
    {
        // 初期状態をセット
        currentScissorAngle = scissorOpenAngle;
        targetScissorAngle = scissorOpenAngle;

        currentArmAngle = armDefaultAngle;
        targetArmAngle = armDefaultAngle;

        if (targetJoint != null)
        {
            initialArmRotation = targetJoint.localRotation;
        }

        if (scissorAudioSource != null) scissorAudioSource.loop = false;
        if (armAudioSource != null) armAudioSource.loop = false;
    }

    void Update()
    {
        // ==========================================
        // 1. 入力の検知
        // ==========================================

        // Aキーを「1回押した瞬間」
        if (Input.GetKeyDown(KeyCode.A))
        {
            // ハサミが動いていない時だけハサミの自動処理をスタート
            if (!isScissorMoving)
            {
                StartCoroutine(ScissorCutRoutine());
            }

            // アームが動いていない時だけアームの自動処理（5秒待ち）をスタート
            if (!isArmMoving)
            {
                StartCoroutine(ArmActionRoutine());
            }
        }

        // ==========================================
        // 2. 角度の滑らかな計算
        // ==========================================

        // Updateの中で常に「目標の角度(target)」に向かって滑らかに変化させる
        currentScissorAngle = Mathf.Lerp(currentScissorAngle, targetScissorAngle, Time.deltaTime * scissorSpeed);
        currentArmAngle = Mathf.Lerp(currentArmAngle, targetArmAngle, Time.deltaTime * armSpeed);

        // ==========================================
        // 3. 実際のオブジェクトに回転を適用
        // ==========================================

        if (leftPart != null && rightPart != null)
        {
            leftPart.localRotation = Quaternion.Euler(0, currentScissorAngle, 0);
            rightPart.localRotation = Quaternion.Euler(0, -currentScissorAngle, 0);
        }

        if (targetJoint != null)
        {
            Quaternion additionalRotation = Quaternion.AngleAxis(currentArmAngle, Vector3.forward);
            targetJoint.localRotation = initialArmRotation * additionalRotation;
        }
    }

    // ==========================================
    // ハサミを1回チョキッと切る自動処理
    // ==========================================
    private IEnumerator ScissorCutRoutine()
    {
        isScissorMoving = true; // 連打防止オン

        // 1. 音を鳴らして、目標角度を「閉じる」にする
        if (scissorAudioSource != null) scissorAudioSource.Play();
        targetScissorAngle = scissorCloseAngle;

        // 2. ハサミが閉じるまで少し待つ（0.2秒）
        yield return new WaitForSeconds(0.2f);

        // 3. 目標角度を「開く」に戻す
        targetScissorAngle = scissorOpenAngle;

        // 少し余裕を持たせてから連打防止を解除
        yield return new WaitForSeconds(0.3f);
        isScissorMoving = false;
    }

    // ==========================================
    // アームを5秒後に動かして元に戻す自動処理
    // ==========================================
    private IEnumerator ArmActionRoutine()
    {
        isArmMoving = true; // 連打防止オン

        // 1. まず指定した時間（5秒）待つ
        yield return new WaitForSeconds(armDelayTime);

        // 2. 音を鳴らして、目標角度を「動く」にする
        if (armAudioSource != null && moveActionSound != null)
        {
            armAudioSource.PlayOneShot(moveActionSound);
        }
        targetArmAngle = armActionAngle;

        // 3. アームが動いた状態で指定した時間待機する（1.5秒）
        yield return new WaitForSeconds(armKeepActionTime);

        // 4. 音を鳴らして、目標角度を「元に戻る」にする
        if (armAudioSource != null && moveReturnSound != null)
        {
            armAudioSource.PlayOneShot(moveReturnSound);
        }
        targetArmAngle = armDefaultAngle;

        // アームが戻りきるまで余裕を持たせてから連打防止を解除
        yield return new WaitForSeconds(1.0f);
        isArmMoving = false;
    }

    // ==========================================
    // 4. マウスで掴んで動かす処理
    // ==========================================
    void OnMouseDown()
    {
        screenPoint = Camera.main.WorldToScreenPoint(transform.position);
        Vector3 mousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
        offset = transform.position - Camera.main.ScreenToWorldPoint(mousePos);
    }

    void OnMouseDrag()
    {
        Vector3 currentScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
        Vector3 currentPosition = Camera.main.ScreenToWorldPoint(currentScreenPoint) + offset;
        transform.position = currentPosition;
    }
}