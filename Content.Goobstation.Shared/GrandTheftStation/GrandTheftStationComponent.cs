using Content.Shared.StatusIcon;
using Robust.Shared.Prototypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content.Goobstation.Shared.GrandTheftStation;
public sealed partial class GrandTheftStationComponent : Component
{
    public ProtoId<FactionIconPrototype> StatusIcon { get; set; } = "ThrallFaction";
}
