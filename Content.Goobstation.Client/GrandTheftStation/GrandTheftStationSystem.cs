using Content.Goobstation.Shared.GrandTheftStation;
using Content.Goobstation.Shared.Shadowling.Components;
using Content.Shared.StatusIcon.Components;
using Robust.Shared.Prototypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content.Goobstation.Client.GrandTheftStation;
public sealed class GrandTheftStationSystem : SharedGrandTheftStationSystem
{
    [Dependency] private readonly IPrototypeManager _prototype = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<GrandTheftStationComponent, GetStatusIconsEvent>(GetRoleIcon);
    }

    private void GetRoleIcon(Entity<GrandTheftStationComponent> ent, ref GetStatusIconsEvent args)
    {
        if (HasComp<GrandTheftStationComponent>(ent))
            return;

        var iconProto = _prototype.Index(ent.Comp.StatusIcon);
        args.StatusIcons.Add(iconProto);
    }
}
