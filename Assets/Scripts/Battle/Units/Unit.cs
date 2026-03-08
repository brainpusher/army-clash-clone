using System;
using ArmyClash.Data;
using UnityEngine;
using UnityEngine.AI;

namespace ArmyClash.Battle
{
    public sealed class Unit : MonoBehaviour
    {
        private const float HitFlashDuration = 0.15f;
        private const float AttackPunchScale = 1.3f;
        private const float PunchDuration = 0.12f;

        [SerializeField] private MeshRenderer _renderer;
        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private MeshRenderer _teamCircleRenderer;

        private UnitMovement _movement;
        private UnitStats _stats;
        private float _currentHp;
        private float _attackTimer;
        private Unit _target;
        private int _teamIndex;
        private bool _isDead;
        private Color _baseColor;
        private float _baseScale;
        private float _hitFlashTimer;
        private float _punchTimer;
        private Unit _lastAttacker;

        public int TeamIndex => _teamIndex;
        public bool IsDead => _isDead;
        public float CurrentHp => _currentHp;

        public event Action<Unit, Unit> Died;

        public void Initialize(
            UnitStats stats, int teamIndex,
            Color bodyColor, Material teamCircleMaterial)
        {
            _stats = stats;
            _currentHp = _stats.Hp;
            _teamIndex = teamIndex;
            _isDead = false;
            _attackTimer = 0f;
            _target = null;
            _baseScale = transform.localScale.x;

            _renderer.material.color = bodyColor;
            _baseColor = bodyColor;
            _teamCircleRenderer.sharedMaterial = teamCircleMaterial;

            _movement = new UnitMovement(_agent, transform, _baseScale);
            _movement.Initialize(_stats.Speed);
        }

        public void Tick(float deltaTime)
        {
            if (_isDead)
            {
                return;
            }

            UpdateVisualEffects(deltaTime);

            if (_target == null || _target.IsDead)
            {
                _target = null;
                _movement.Stop();
                return;
            }

            Vector3 targetPos = _target.transform.position;
            float distance = Vector3.Distance(transform.position, targetPos);

            if (_movement.ShouldAttack(distance))
            {
                _movement.StandAndFace(targetPos);
                PerformAttack(deltaTime);
            }
            else
            {
                _movement.MoveToward(targetPos);
            }
        }

        public void WarpTo(Vector3 position)
        {
            _movement.Warp(position);
        }

        public void SetTarget(Unit target)
        {
            _target = target;
        }

        public bool NeedsTarget()
        {
            return !_isDead && (_target == null || _target.IsDead);
        }

        public void TakeDamage(float damage, Unit attacker)
        {
            if (_isDead)
            {
                return;
            }

            _lastAttacker = attacker;
            _currentHp -= damage;
            _hitFlashTimer = HitFlashDuration;

            if (_currentHp <= 0f)
            {
                _currentHp = 0f;
                Die();
            }
        }

        private void PerformAttack(float deltaTime)
        {
            _attackTimer += deltaTime;
            if (_attackTimer < _stats.AtkSpd)
            {
                return;
            }

            _attackTimer = 0f;

            if (_target != null && !_target.IsDead)
            {
                _target.TakeDamage(_stats.Atk, this);
                _punchTimer = PunchDuration;
            }
        }

        private void Die()
        {
            _isDead = true;
            _movement.Stop();
            Died?.Invoke(this, _lastAttacker);
            gameObject.SetActive(false);
        }

        private void UpdateVisualEffects(float deltaTime)
        {
            if (_hitFlashTimer > 0f)
            {
                _hitFlashTimer -= deltaTime;
                float t = _hitFlashTimer / HitFlashDuration;
                _renderer.material.color = Color.Lerp(_baseColor, Color.white, t);
            }

            if (_punchTimer > 0f)
            {
                _punchTimer -= deltaTime;
                float t = Mathf.Clamp01(_punchTimer / PunchDuration);
                float s = Mathf.Lerp(_baseScale, _baseScale * AttackPunchScale, t);
                transform.localScale = Vector3.one * s;
            }
        }
    }
}
