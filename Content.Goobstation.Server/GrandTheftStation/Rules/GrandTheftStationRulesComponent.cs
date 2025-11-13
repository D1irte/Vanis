// SPDX-FileCopyrightText: 2025 Vanis <D1irte@gmail.com>
//
// SPDX-License-Identifier: AGPL-3.0-or-later

namespace Content.Goobstation.Server.GrandTheftStation.Rules;

[RegisterComponent, Access(typeof(GrandTheftStationRuleSystem))]
public sealed partial class GrandTheftStationRulesComponent : Component
{
    [DataField]
    public GrandTheftStationWinCondition WinCondition = GrandTheftStationWinCondition.Failure;
}
public enum GrandTheftStationWinCondition : byte
{
    Win,
    Failure
}
