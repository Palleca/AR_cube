using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Vivant/VivantConfiguration")]
public class VivantConfiguration : ScriptableObject
{
    [Header("Apparence")]
    public Vector2 tailleRandom;
    public Vector2 masseRandom;
    public List<Material> materials;

    [Header("Mouvements")]
    public float rayonMouvement;
    public Vector2 tempsAttente;

    [Header("Vitesses")]
    public float acceleration;
    public float vitesseMax;

    [Header("Saut")]
    public Vector2 tempsSaut;
    public float forceSaut;
}
