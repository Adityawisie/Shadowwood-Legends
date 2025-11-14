using UnityEngine;
using UnityEngine.Rendering;

public class EntityAnimationEvents : MonoBehaviour
{
    private Entity player;
    private void Awake()
    {
        player = GetComponentInParent<Entity>();
    }
    public void DamageTargets() => player.DamageTargets();

    private void DisableMovementJump() => player.EnableJumpMovement(false);
    private void EnableMovementJump()=> player.EnableJumpMovement(true);
}
