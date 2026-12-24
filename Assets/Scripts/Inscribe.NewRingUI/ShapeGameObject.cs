using Inscribe.Core;
using Inscribe.Shapes;
using System;
using System.Collections.Generic;
using UnityEditor.MPE;

namespace Inscribe.NewRingUI
{
    public class ShapeGameObject : PickUp
    {
        public ShapeTypes shapeType;
        public List<ShapeStats> shapeStats = new List<ShapeStats>();
        public ShapeDropTable dropTable;
        protected override void PickUpAction()
        {
            var icon = dropTable.GetIcon(shapeType);
            var stats = dropTable.GetShapeStats(shapeType);
            var item = ShapeFactory.Create(shapeType, icon, stats, PlayerStats.Instance);
            ShapeReserve.Instance.Add(DataFactory.Create(shapeType, icon, stats, item));
            RingScreen.Instance.Show();
            Destroy(gameObject);
        }
    }
}

