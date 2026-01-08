using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;

public class Player : Tank {
    [SerializeField]
    private ParticleSystem strongShotChargeParticle;
    [SerializeField]
    private ParticleSystem strongShotChargedParticle;
    [SerializeField]
    private ParticleSystem strongShotParticle;
    private PlayerInput playerInput;
    private Vector2 moveInput;
    private Vector2 aimInput;
    private bool strongShot;
    public IItem haveItem { get;  private set; }

    [SerializeField]
    private AudioClip getItem;

    public override void EditModeStart() {
        base.EditModeStart();
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        playerInput.DeactivateInput();
    }
    public override void PlayModeStart() {
        base.PlayModeStart();
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        playerInput.ActivateInput();
        haveItem = null;
        // DebugUtility.Log("player PlayModeStart", this.gameObject.GetInstanceID());
    }

    public override void PlayModeUpdate() {
        Move(moveInput, moveSpeed);
        RotateHead(aimInput);
    }

    public void OnMove(InputAction.CallbackContext context) {
        // if (isBroken || !canMove) return;
        moveInput = context.ReadValue<Vector2>();
    }
    public void OnAim(InputAction.CallbackContext context) {
        // if (isBroken || !canMove) return;
        if (Camera.main == null) return;
        aimInput = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
    }
    public void OnShot(InputAction.CallbackContext context) {
        // if (isBroken || !canMove) return;
        // DebugUtility.Log("shot", context.phase);
        if (context.started) {
            strongShot = false;
            if (haveItem != null) strongShotChargeParticle.Play();
        } else if (context.canceled) {
            strongShotChargeParticle.Stop();
            if (strongShot && haveItem != null) {
                strongShotParticle.Play();
                haveItem.ItemUsed();
            } else Shot();
        }
    }
    public void OnBomb(InputAction.CallbackContext context) {
        // if (isBroken || !canMove) return;
        if (!context.performed) return;
        SetBomb();
    }
    public void OnStrongShot(InputAction.CallbackContext context) {
        // DebugUtility.Log("strong shot", context.phase);
        if (haveItem == null) return;
        if (context.performed) {
            strongShot = true;
            strongShotChargeParticle.Stop();
            strongShotChargedParticle.Play();
        }
    }

    public void GetItem(IItem item) {
        // DebugUtility.Log("GetItem", item);
        SoundManager.Instance.Play(getItem);
        haveItem = item;
        GameManager.Instance.SetItemPanel(item.ItemSprite);
    }

    protected override void Broken() {
        // if (GameManager.Instance.currentMode == GameManager.Mode.Play) GameManager.Instance.PlayerBroken();
        GameManager.Instance.PlayerBroken();
    }
    protected override void AfterBroken() {
        // if (GameManager.Instance.currentMode == GameManager.Mode.Try) GameManager.Instance.PlayerBroken();
    }

    // private void OnDestroy()
    // {
    //     DebugUtility.Log("player destroyed", this.gameObject.GetInstanceID());
    // }
}
