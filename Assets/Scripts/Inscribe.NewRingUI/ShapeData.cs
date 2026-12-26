using System;
using UnityEngine;
using Inscribe.Shapes;
namespace Inscribe.NewRingUI
{
    public class StatData
    {
        public bool normalColor;
        public string stat;
        
        public StatData()
        {
            normalColor = true;
            stat = String.Empty;
        }
        public StatData(bool normalColor, string stat)
        {
            this.normalColor = normalColor;
            this.stat = stat;
        }
    }
    public class ShapeData
    {
        [SerializeField] private string displayName;
        [SerializeField] private Texture2D icon;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private StatData[] statLines;

        public Shape shape { get; private set; }
        public string DisplayName => displayName;
        public Texture2D Icon => icon;
        public Color Color => color;
        public StatData[] StatLines => statLines;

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


        public ShapeData(string n, Texture2D i, Color c, StatData[] s, Shape sh = null)
        {
            displayName = n;
            icon = i;
            color = c;
            statLines = new StatData[s.Length];
            Array.Copy(s, statLines, s.Length);
            shape = sh;
        }

        public void setQuestionMark(bool toggle)
        {
            //enable the thing between the items. or remove entirely
        }
    }
}
