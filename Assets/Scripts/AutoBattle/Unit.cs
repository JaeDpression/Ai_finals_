using UnityEngine;
using System.Collections;

namespace AutoBattle
{
    public class Unit : MonoBehaviour
    {
        public UnitData unitData;
        public int currentHealth;
        public bool useProceduralAnimation = true;
        private Unit target;
        private float lastAttackTime, searchTimer, bobTimer;
        private bool isDead = false, hasAnimatorController;
        private Animator animator;
        private const float SEARCH_INTERVAL = 0.2f;

        public void Initialize(UnitData data)
        {
            unitData = data;
            currentHealth = data.maxHealth;
            animator = GetComponentInChildren<Animator>();
            searchTimer = Random.Range(0f, SEARCH_INTERVAL);
            
            if (animator != null)
            {
                hasAnimatorController = animator.runtimeAnimatorController != null;
            }

            Renderer rend = GetComponentInChildren<Renderer>();
            if (rend != null) rend.material.color = data.unitColor;
        }

        private void SetAnimatorBool(string paramName, bool value)
        {
            if (animator != null && hasAnimatorController && animator.GetBool(paramName) != value)
                animator.SetBool(paramName, value);
        }

        private void SetAnimatorTrigger(string paramName)
        {
            if (animator != null && hasAnimatorController) animator.SetTrigger(paramName);
        }

        void Update()
        {
            if (isDead)
            {
                if (useProceduralAnimation && !hasAnimatorController)
                    transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 5f);
                return;
            }

            searchTimer += Time.deltaTime;
            if (target == null || target.isDead || searchTimer >= SEARCH_INTERVAL)
            {
                FindTarget();
                searchTimer = 0f;
            }

            if (target != null)
            {
                if (Vector3.Distance(transform.position, target.transform.position) <= unitData.attackRange)
                {
                    SetAnimatorBool("IsMoving", false);
                    Attack();
                }
                else MoveToTarget();
            }
            else
            {
                SetAnimatorBool("IsMoving", false);
                if (useProceduralAnimation && !hasAnimatorController) DoProceduralIdle();
            }
        }

        private void FindTarget()
        {
            Unit[] allUnits = FindObjectsByType<Unit>(FindObjectsSortMode.None);
            float bestScore = float.MaxValue;
            target = null;

            foreach (Unit unit in allUnits)
            {
                if (unit == null || unit == this || unit.isDead || unit.unitData == null || unit.unitData.faction == unitData.faction) continue;
                float sqrDistance = (unit.transform.position - transform.position).sqrMagnitude;
                float score = sqrDistance * (1f + (unit.currentHealth / (float)unit.unitData.maxHealth));
                
                if (score < bestScore)
                {
                    bestScore = score;
                    target = unit;
                }
            }
        }

        private void MoveToTarget()
        {
            SetAnimatorBool("IsMoving", true);
            if (useProceduralAnimation && !hasAnimatorController) DoProceduralMove();
            transform.position += (target.transform.position - transform.position).normalized * unitData.moveSpeed * Time.deltaTime;
            transform.LookAt(target.transform.position);
        }

        private void DoProceduralIdle()
        {
            bobTimer += Time.deltaTime * 2f;
            transform.position = new Vector3(transform.position.x, 0.5f + Mathf.Sin(bobTimer) * 0.1f, transform.position.z);
        }

        private void DoProceduralMove()
        {
            bobTimer += Time.deltaTime * 10f;
            transform.position = new Vector3(transform.position.x, 0.5f + Mathf.Abs(Mathf.Sin(bobTimer)) * 0.2f, transform.position.z);
            transform.rotation *= Quaternion.Euler(0, 0, Mathf.Sin(bobTimer) * 5f);
        }

        private void Attack()
        {
            if (Time.time >= lastAttackTime + (1f / unitData.attackRate))
            {
                SetAnimatorTrigger("Attack");
                if (useProceduralAnimation && !hasAnimatorController) StartCoroutine(DoProceduralAttack());
                target.TakeDamage(unitData.attackDamage);
                lastAttackTime = Time.time;
            }
        }

        private IEnumerator DoProceduralAttack()
        {
            Vector3 startPos = transform.position, forward = transform.forward;
            float t = 0;
            while (t < 0.2f) { t += Time.deltaTime; transform.position = startPos + forward * (t * 5f); yield return null; }
            while (t > 0) { t -= Time.deltaTime; transform.position = startPos + forward * (t * 5f); yield return null; }
            transform.position = startPos;
        }

        public void TakeDamage(int damage)
        {
            if (isDead) return;
            currentHealth -= damage;
            if (currentHealth <= 0) Die();
        }

        private void Die()
        {
            isDead = true;
            SetAnimatorBool("IsMoving", false);
            if (animator != null && hasAnimatorController)
            {
                animator.ResetTrigger("Attack");
                animator.SetTrigger("Die");
                StartCoroutine(DeactivateAfterDelay(2f));
            }
            else
            {
                if (useProceduralAnimation) StartCoroutine(DeactivateAfterDelay(1f));
                else gameObject.SetActive(false);
            }
        }

        private IEnumerator DeactivateAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            gameObject.SetActive(false);
        }
    }
}
