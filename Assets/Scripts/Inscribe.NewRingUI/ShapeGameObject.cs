using Inscribe.Core;
using System.Collections.Generic;
using Inscribe.Shapes;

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
            ShapeReserve.Instance.Add(ShapeDataFactory.Create(shapeType,icon,stats,item));
            Destroy(gameObject);
        }
    }
}

