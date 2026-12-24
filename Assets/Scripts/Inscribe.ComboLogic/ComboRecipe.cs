using Inscribe.Shapes;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.ComboLogic
{
    public enum ComboCategory { Offense, Defense, Mobility, Hybrid }
    [CreateAssetMenu(fileName = "New Recipe", menuName = "Inscribe/New Recipe")]
    public class ComboRecipe : ScriptableObject
    {
        public int Fragments;
        public ShapeTypes shape1;
        public ShapeTypes shape2;
        public ComboType comboType;
        public ComboCategory category;
        public string comboName;
        [TextArea] public string description;
        [TextArea] public string shortDescription;
        public List<ShapeStats> statModifiers = new List<ShapeStats>();
        public string heading;
    }
}