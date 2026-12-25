using ProjectCraft._Server;
using UnityEngine;

namespace ProjectCraft._Client
{
    [RequireComponent(typeof(ServerMovementController))]
    [RequireComponent(typeof(ServerCombatController))]
    [RequireComponent(typeof(ServerPlayerEntity))]
    public class ClientPlayerAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;

        private ServerMovementController _movement;
        private ServerCombatController _combat;
        private ServerPlayerEntity _player;

        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        private void Awake()
        {
            _movement = GetComponent<ServerMovementController>();
            _combat = GetComponent<ServerCombatController>();
            _player = GetComponent<ServerPlayerEntity>();

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }

        private void OnEnable()
        {
            if (_combat != null) _combat.OnAttackExecuted += HandleAttack;
        }

        private void OnDisable()
        {
            if (_combat != null) _combat.OnAttackExecuted -= HandleAttack;
        }

        private void Update()
        {
            if (animator == null) return;

            bool isDead = _player != null && _player.IsDead;
            animator.SetBool(IsDeadHash, isDead);

            if (!isDead && _movement != null)
            {
                animator.SetBool(IsMovingHash, _movement.IsMoving);
            }
        }

        private void HandleAttack()
        {
            if (animator != null)
            {
                animator.SetTrigger(AttackHash);
            }
        }
    }
}