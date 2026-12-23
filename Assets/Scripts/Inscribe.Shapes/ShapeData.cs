using NUnit.Framework.Constraints;
using System;
using UnityEngine;

namespace Inscribe.Shapes
{
    public class ShapeData
    {
        [SerializeField] private string displayName;
        [SerializeField] private Texture2D icon;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private string[] statLines;
        [SerializeField] private Shape shape;
        public ShapeTypes shapeType;
        public string DisplayName => displayName;
        public Texture2D Icon => icon;
        public Color Color => color;
        public string[] StatLines => statLines;


        public ShapeData(string n,Texture2D i,Color c, string[] s,Shape sh)
        {
            displayName = n;
            icon = i;
            color = c;
            statLines = new string[s.Length];
            Array.Copy(s,statLines, s.Length);
            shape = sh;
        }
    }
}
