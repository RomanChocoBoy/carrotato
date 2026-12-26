using System.Collections.Generic;
using UnityEngine;

public class Seed : MonoBehaviour
{
    // Одно семечко может задеть каждого фермера только один раз.
    public readonly List<Farmer> hits = new List<Farmer>();
}
