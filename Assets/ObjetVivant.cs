using UnityEngine;

public class ObjetVivant : MonoBehaviour
{
    [Header("Refs")]
    public VivantConfiguration configuration;
    public MeshRenderer renderer;
    public Rigidbody rb;

    [Header("Layers")]
    public LayerMask layerSol;
    public LayerMask layerVivant;

    private Vector3 _target;
    private float _targetTimer;

    private float _jumpTimer;

    private void Start()
    {
        // Taille aleatoire
        float r = Random.value;
        float taille = Mathf.Lerp(configuration.tailleRandom.x, configuration.tailleRandom.y, r);
        transform.localScale = new Vector3(taille, taille, taille);

        // Masse aleatoire
        float rm = Random.value;
        float masse = Mathf.Lerp(configuration.masseRandom.x, configuration.masseRandom.y, rm);
        rb.mass = masse;

        // Material aleatoire (TP: sharedMaterial)
        int mIndex = Random.Range(0, configuration.materials.Count);
        renderer.sharedMaterial = configuration.materials[mIndex];

        // Premier choix de cible rapidement
        _target = rb.position;
        _targetTimer = 0;

        // Timer de saut
        _jumpTimer = Random.Range(configuration.tempsSaut.x, configuration.tempsSaut.y);
    }

    private void Update()
    {
        // Choix de cible toutes les X secondes
        _targetTimer -= Time.deltaTime;

        if (_targetTimer <= 0)
        {
            if (TryPickTarget(out _target))
            {
                _targetTimer = Random.Range(configuration.tempsAttente.x, configuration.tempsAttente.y);
            }
            else
            {
                _targetTimer = 0.1f;
            }
        }

        // Saut de temps en temps
        _jumpTimer -= Time.deltaTime;

        if (_jumpTimer <= 0)
        {
            rb.AddForce(Vector3.up * configuration.forceSaut, ForceMode.Impulse);
            _jumpTimer = Random.Range(configuration.tempsSaut.x, configuration.tempsSaut.y);
        }
    }

    private void FixedUpdate()
    {
        Vector3 to = (_target - rb.position);
        to.y = 0;

        if (to.sqrMagnitude < 0.0001f)
            return;

        rb.AddForce(to.normalized * configuration.acceleration, ForceMode.Acceleration);

        // Important: sur Rigidbody (3D), c'est "velocity" (pas linearVelocity)
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, configuration.vitesseMax);
    }

    private bool TryPickTarget(out Vector3 t)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 p = transform.position + new Vector3(
                Random.Range(-configuration.rayonMouvement, configuration.rayonMouvement),
                10,
                Random.Range(-configuration.rayonMouvement, configuration.rayonMouvement)
            );

            RaycastHit hit;

            // 1) Trouver le sol
            if (Physics.Raycast(p, Vector3.down, out hit, 20, layerSol) == false)
                continue;

            // 2) Verifier qu'il n'y a pas deja un "vivant" a cet endroit
            if (Physics.SphereCast(p, 0.5f, Vector3.down, out hit, 10, layerVivant))
                continue;

            // Garder la meme hauteur (Y) que l'objet
            t = new Vector3(hit.point.x, transform.position.y, hit.point.z);
            return true;
        }

        t = Vector3.zero;
        return false;
    }
}
