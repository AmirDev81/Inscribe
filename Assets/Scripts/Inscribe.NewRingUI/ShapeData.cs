using System;
using UnityEngine;
using Inscribe.ComboLogic;
using Inscribe.Shapes;
using System.Dynamic;
namespace Inscribe.NewRingUI
{
    public class ShapeData : IComboSlot
    {
        [SerializeField] private string displayName;
        [SerializeField] private Texture2D icon;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private string[] statLines;

        public Shape shape { get; private set; }
        public string DisplayName => displayName;
        public Texture2D Icon => icon;
        public Color Color => color;
        public string[] StatLines => statLines;

        public int Index => GetIndex();

        private int index = -1;


        public void SetIndex(int idx)
        {
            index = idx;
        }

        public int GetIndex()
        {
            return index;
        }


        public ShapeData(string n, Texture2D i, Color c, string[] s, Shape sh = null)
        {
            displayName = n;
            icon = i;
            color = c;
            statLines = new string[s.Length];
            Array.Copy(s, statLines, s.Length);
            shape = sh;
        }

        public void setQuestionMark(bool toggle)
        {
            //enable the thing between the items. or remove entirely
        }
    }
}
