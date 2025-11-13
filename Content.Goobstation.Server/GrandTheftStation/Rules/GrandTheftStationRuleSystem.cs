// SPDX-FileCopyrightText: 2025 Vanis <D1irte@gmail.com>
//
// SPDX-License-Identifier: AGPL-3.0-or-laterusing Content.Server.Antag;

using Content.Server.Antag;
using Content.Server.GameTicking.Rules;
using Content.Server.Mind;
using Content.Shared.Mobs.Systems;
using Content.Shared.NPC.Prototypes;
using Content.Shared.NPC.Systems;
using Content.Shared.Roles;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Content.Goobstation.Server.GrandTheftStation.Rules;
public sealed class GrandTheftStationRuleSystem : GameRuleSystem<GrandTheftStationRulesComponent>
{
    [Dependency] private readonly SharedRoleSystem _role = default!;
    [Dependency] private readonly AntagSelectionSystem _antag = default!;
    [Dependency] private readonly MindSystem _mind = default!;
    [Dependency] private readonly MobStateSystem _mob = default!;
    [Dependency] private readonly NpcFactionSystem _npc = default!;

    //Placeholders, using shadowling as base
    private readonly SoundSpecifier _briefingSound = new SoundPathSpecifier("/Audio/_EinsteinEngines/Shadowling/shadowling.ogg");
    private readonly EntProtoId _mindRole = "MindRoleGrandTheftOperative";
    private readonly ProtoId<NpcFactionPrototype> _grandTheftStationFactionId = "GrandTheftOperative";
    private readonly ProtoId<NpcFactionPrototype> _nanotrasenFactionId = "NanoTrasen";
}
