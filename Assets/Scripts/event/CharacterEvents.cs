using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

internal class CharacterEvents
{
    public static UnityAction <GameObject, int> characterDamaged;
    public static UnityAction<GameObject, int> PlayerDamaged;
    public static UnityAction<GameObject, int> EnemyDamaged;

    public static UnityAction<GameObject, int> characterHealed;
    public static UnityAction<GameObject, string> GetLevel;
}





