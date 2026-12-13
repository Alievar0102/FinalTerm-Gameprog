using DG.Tweening;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    CameraController cmController;
    float position = 0;

    //[SerializeField] LayerMask layers;
    Camera mainCamera;

    [Header("Weapons")]
    public Gun[] guns;              // 0 = HG, 1 = AR
    int currentGun = 0;
    GameObject gun;                 // senjata yang sedang dipegang
    Gun gunScript;
    bool isAiming = false;
    bool isFire = false;
    bool firePressed = false;       // ada klik baru (untuk semi-auto)
    public float bulletRandomRotation = 0f;
    float timerFire = 0f;

    [Header("Gun UI")]
    public Sprite[] gunSprites;
    public Image currentGunImg;
    public TMP_Text ammoText;
    public Image ammoFilled;
    public Sprite[] circleSprite; //0 = Ammo, 1 = Reload
    Animator gunUiAnim;
    public TMP_Text magText;

    private Animator animator;

    public Texture2D[] cursors;

    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject gameOverPanel;

    void Start()
    {
        cmController = FindFirstObjectByType<CameraController>();

        if (mainCamera == null) mainCamera = Camera.main;

        EquipGun(0); // mulai dengan HG

        if (cursors.Length > 0) ApplyCursor(0);
        singleCrsAnimRate = cursorAnimRate / cursors.Length;
        currentCrsAnimRate = singleCrsAnimRate;

        animator = GetComponent<Animator>();

        gunUiAnim = ammoFilled.GetComponent<Animator>();
    }

    void Update()
    {
        aimMouse();

        pausePanel.SetActive(value: GameState.Instance.currentState == GameState.State.Paused);
        winPanel.SetActive(value: GameState.Instance.currentState == GameState.State.Win);
        gameOverPanel.SetActive(value: GameState.Instance.currentState == GameState.State.GameOver);
    }

    private void FixedUpdate()
    {
        #region FIRE
        if (timerFire < gunScript.fireRate)
        {
            timerFire += Time.fixedDeltaTime;
        }
        else
        {
            // AR: cukup ditahan. HG: harus ada klik baru.
            bool wantShoot = gunScript.isAutomatic ? isFire : firePressed;

            if (wantShoot)
            {
                if (gunScript.CanShoot())
                {
                    bulletRandomRotation = gunScript.bulletSpread * (isAiming ? 1f : gunScript.bulletSpreadMultiplier);
                    Shoot(gunScript.bulletPrefab);
                    gunScript.UseAmmo();
                }
                else if (!gunScript.IsReloading)
                {
                    gunScript.PlayEmptySound(); // mag kosong: klik
                }

                timerFire = 0f;
                firePressed = false;
            }
        }

        currentGunImg.sprite = gunSprites[currentGun];
        ammoText.text = gunScript.currentAmmo.ToString() + "/";
        magText.text = (currentGun == 1) ? gunScript.currentMags.ToString() : "∞";

        if(gunScript.IsReloading)
        {
            ammoFilled.fillAmount = 1f;
            ammoFilled.sprite = circleSprite[1];
            gunUiAnim.SetBool("isReloadingAnim", true);
        }
        else
        {
            ammoFilled.sprite = circleSprite[0];
            ammoFilled.DOFillAmount((float)gunScript.currentAmmo / gunScript.magSize, 0.2f);
            gunUiAnim.SetBool("isReloadingAnim", false);
        }
        #endregion

        #region anim
        //cursor
        if (isAiming && currentCursor < cursors.Length - 1)
        {
            if (timerCursor <= cursorAnimRate)
            {
                timerCursor += Time.fixedDeltaTime;
                if (timerCursor >= currentCrsAnimRate)
                {
                    currentCursor++;
                    if (currentCrsAnimRate <= cursorAnimRate) currentCrsAnimRate += singleCrsAnimRate;
                    ApplyCursor(currentCursor);
                }
            }
        }
        else if (!isAiming && currentCursor > 0)
        {
            if (timerCursor >= 0)
            {
                timerCursor -= Time.fixedDeltaTime;
                if (timerCursor <= currentCrsAnimRate)
                {
                    currentCursor--;
                    if (currentCrsAnimRate > 0) currentCrsAnimRate -= singleCrsAnimRate;
                    ApplyCursor(currentCursor);
                }
            }
        }
        #endregion
    }

    #region aim
    void aimMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        Plane aimPlane = new Plane(Vector3.up, gun.transform.position);

        if (aimPlane.Raycast(ray, out float rayDistance))
        {
            Vector3 targetPoint = ray.GetPoint(rayDistance);

            Debug.DrawLine(gun.transform.position, targetPoint, Color.red);

            Vector3 lookDirection = targetPoint - transform.position;
            lookDirection.y = 0f;

            if (lookDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }
    }

    void OnAim(InputValue value)
    {
        isAiming = value.isPressed;
        StarterAssetsInputs sa = GetComponent<StarterAssetsInputs>();
        sa.isAimSA = isAiming;
    }

    int currentCursor = 0;
    public float cursorAnimRate = 1f;
    float currentCrsAnimRate = 0f;
    float singleCrsAnimRate = 0f;
    float timerCursor = 0f;

    void ApplyCursor(int index)
    {
        Texture2D tex = cursors[index];
        if (tex == null) return;

        Vector2 hotspot = new Vector2(tex.width/3f, tex.height/3f);

        UnityEngine.Cursor.SetCursor(tex, hotspot, CursorMode.Auto);
    }
    #endregion

    #region fire
    void OnFire(InputValue value)
    {
        isFire = value.isPressed;
        if (value.isPressed) firePressed = true; // catat klik untuk semi-auto
    }

    void OnReload(InputValue value)
    {
        gunScript.StartReload();
    }

    void OnWeapon1(InputValue value) { EquipGun(0); }
    void OnWeapon2(InputValue value) { EquipGun(1); }

    void EquipGun(int index)
    {
        if (index < 0 || index >= guns.Length) return;
        if (gunScript != null && index == currentGun) return; // sudah dipegang

        currentGun = index;
        for (int i = 0; i < guns.Length; i++)
        {
            guns[i].gameObject.SetActive(i == index);
        }

        gunScript = guns[index];
        gun = gunScript.gameObject;
        timerFire = 0f; // jeda kecil saat ganti senjata
    }

    public int CurrentGunIndex => currentGun; // dibaca HUD nanti

    void Shoot(GameObject bulletPrefab)
    {
        animator.SetTrigger("Shoot");
        Instantiate(bulletPrefab, gun.transform.position, transform.rotation * Quaternion.Euler(0f, Random.Range(-bulletRandomRotation, bulletRandomRotation), 0f));
        gunScript.PlayShootSound();
    }
    #endregion

    void OnCameraMove(InputValue value)
    {
        if (cmController)
        {
            position += value.Get<float>();
            if (position < 0) position = 3;
            else if (position > 3) position = 0;

            if (position == 0) cmController.CameraChangeRotation(-45);
            else if (position == 1) cmController.CameraChangeRotation(-135);
            else if (position == 2) cmController.CameraChangeRotation(135);
            else if (position == 3) cmController.CameraChangeRotation(45);
        }
    }
}