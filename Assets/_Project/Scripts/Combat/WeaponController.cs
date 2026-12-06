using System;
using System.Collections;
using ProjectStrike.Core;
using ProjectStrike.GameMode;
using ProjectStrike.Player;
using UnityEngine;

namespace ProjectStrike.Combat
{
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private float range = 100f;
        [SerializeField] private int damage = 25;
        [SerializeField] private float roundsPerSecond = 8f;
        [SerializeField] private float reloadDuration = 1.5f;
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private int startingReserve = 90;
        [SerializeField] private float recoilPerShot = 0.8f;
        [SerializeField] private float spreadDegrees = 0.5f;
        [SerializeField] private float tracerDuration = 0.05f;

        private PlayerInputHandler input;
        private PlayerLook look;
        private HealthComponent health;
        private AmmoMagazine magazine;
        private LayerMask hitMask;
        private float nextFireTime;
        private bool isReloading;
        private AudioSource audioSource;
        private AudioClip shotClip;
        private AudioClip reloadClip;
        private Material tracerMaterial;

        public event Action AmmoChanged;
        public event Action<bool> HitConfirmed;

        public int Ammo { get { return magazine != null ? magazine.Ammo : 0; } }
        public int Reserve { get { return magazine != null ? magazine.Reserve : 0; } }
        public int MagazineSize { get { return magazine != null ? magazine.MagazineSize : magazineSize; } }

        public WeaponState State
        {
            get
            {
                if (isReloading)
                {
                    return WeaponState.Reloading;
                }

                return magazine != null && magazine.IsEmpty ? WeaponState.Empty : WeaponState.Ready;
            }
        }

        private void Awake()
        {
            input = GetComponent<PlayerInputHandler>();
            look = GetComponent<PlayerLook>();
            health = GetComponent<HealthComponent>();
            magazine = new AmmoMagazine(magazineSize, startingReserve);
            magazine.Changed += OnMagazineChanged;

            if (viewCamera == null)
            {
                viewCamera = GetComponentInChildren<Camera>();
            }

            int playerLayer = LayerMask.NameToLayer("Player");
            hitMask = playerLayer >= 0 ? ~(1 << playerLayer) : ~0;

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            shotClip = CreateShotClip();
            reloadClip = CreateReloadClip();

            Shader tracerShader = Shader.Find("Sprites/Default");
            if (tracerShader != null)
            {
                tracerMaterial = new Material(tracerShader);
            }
        }

        private void OnDisable()
        {
            isReloading = false;
            StopAllCoroutines();
        }

        private void OnDestroy()
        {
            if (tracerMaterial != null)
            {
                Destroy(tracerMaterial);
            }
        }

        public void ResetState()
        {
            StopAllCoroutines();
            isReloading = false;
            nextFireTime = 0f;
            magazine = new AmmoMagazine(magazineSize, startingReserve);
            magazine.Changed += OnMagazineChanged;
            OnMagazineChanged(magazine.Ammo, magazine.Reserve);
        }

        private void OnMagazineChanged(int ammo, int reserve)
        {
            if (AmmoChanged != null)
            {
                AmmoChanged();
            }
        }

        private void Update()
        {
            if (input == null || (health != null && !health.IsAlive))
            {
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            if (RoundManager.Instance != null && !RoundManager.Instance.CanAct)
            {
                return;
            }

            if (input.ReloadPressed)
            {
                StartReload();
            }

            if (input.FireHeld)
            {
                TryFire();
            }
        }

        public bool TryFire()
        {
            if (viewCamera == null || magazine == null || isReloading || Time.time < nextFireTime || magazine.IsEmpty)
            {
                return false;
            }

            if (health != null && !health.IsAlive)
            {
                return false;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                return false;
            }

            if (RoundManager.Instance != null && !RoundManager.Instance.CanAct)
            {
                return false;
            }

            nextFireTime = Time.time + 1f / Mathf.Max(0.01f, roundsPerSecond);
            magazine.TryConsume();

            Vector3 direction = viewCamera.transform.forward;
            if (spreadDegrees > 0f)
            {
                float spread = spreadDegrees;
                Quaternion spreadRotation = Quaternion.Euler(
                    UnityEngine.Random.Range(-spread, spread),
                    UnityEngine.Random.Range(-spread, spread),
                    0f);
                direction = viewCamera.transform.rotation * spreadRotation * Vector3.forward;
            }

            Ray ray = new Ray(viewCamera.transform.position, direction);
            RaycastHit hit;
            Vector3 endPoint = ray.origin + direction * range;

            if (Physics.Raycast(ray, out hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                endPoint = hit.point;

                IDamageable damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(damage);
                }

                if (HitConfirmed != null)
                {
                    HitConfirmed(damageable != null);
                }
            }

            SpawnTracer(ray.origin, endPoint);

            if (audioSource != null && shotClip != null)
            {
                audioSource.PlayOneShot(shotClip, 0.35f);
            }

            if (look != null)
            {
                look.ApplyRecoil(recoilPerShot);
            }

            return true;
        }

        private void SpawnTracer(Vector3 start, Vector3 end)
        {
            GameObject tracerObject = new GameObject("Tracer");
            LineRenderer line = tracerObject.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.startWidth = 0.025f;
            line.endWidth = 0.01f;
            line.startColor = new Color(1f, 0.85f, 0.3f);
            line.endColor = new Color(1f, 0.85f, 0.3f, 0f);

            if (tracerMaterial != null)
            {
                line.sharedMaterial = tracerMaterial;
            }

            Destroy(tracerObject, tracerDuration);
        }

        private AudioClip CreateShotClip()
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.RoundToInt(sampleRate * 0.08f);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Exp(-t * 45f);
                float tone = Mathf.Sin(2f * Mathf.PI * 180f * t) * 0.35f;
                float noise = UnityEngine.Random.Range(-0.35f, 0.35f);
                samples[i] = (tone + noise) * envelope;
            }

            AudioClip clip = AudioClip.Create("Shot", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateReloadClip()
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.RoundToInt(sampleRate * 0.16f);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float firstClick = t < 0.05f ? Mathf.Sin(2f * Mathf.PI * 900f * t) * Mathf.Exp(-t * 80f) : 0f;
                float secondClick = t > 0.08f ? Mathf.Sin(2f * Mathf.PI * 650f * (t - 0.08f)) * Mathf.Exp(-(t - 0.08f) * 70f) : 0f;
                samples[i] = (firstClick + secondClick) * 0.5f;
            }

            AudioClip clip = AudioClip.Create("Reload", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public void StartReload()
        {
            if (isReloading || magazine == null || magazine.IsFull || magazine.Reserve <= 0)
            {
                return;
            }

            if (health != null && !health.IsAlive)
            {
                return;
            }

            if (audioSource != null && reloadClip != null)
            {
                audioSource.PlayOneShot(reloadClip, 0.25f);
            }

            StartCoroutine(ReloadRoutine());
        }

        private IEnumerator ReloadRoutine()
        {
            isReloading = true;
            OnMagazineChanged(magazine.Ammo, magazine.Reserve);
            yield return new WaitForSeconds(reloadDuration);
            magazine.Reload();
            isReloading = false;
            OnMagazineChanged(magazine.Ammo, magazine.Reserve);
        }
    }
}
