namespace LME.Core.Entities.Enums
{
    public enum VehicleStatus
    {
        Idle = 0,
        Working = 1,
        InWorkshop = 2,
        SpecialAssignement = 3,
        OnSales = 4,
        //MovedToEcobus = 5,
        Disabled = 6,
        SiezedByAuthority = 7,
        Accidented = 8,
        NoCaptain = 9,
        BrokenDown = 10,
        Patrol = 11,
        TerminalUse = 12,
        RepairRequested = 13,
        WorkshopReleased = 14,
        TripDenied = 15,
        PoliceStation = 16,
        InWorkshopAndAssigned = 17,
        Pickup = 18,
        DueForService = 19,
        InTransit = 20,
        Rescue = 21,
        All = 22
    }

    public enum VehicleStatus2
    {
        Idle = 0,
        Working = 1,
        InWorkshop = 2,
        Disabled = 3,
        Accidented = 4,
        NoDriver = 5,
        BrokenDown = 6,
        TerminalUse = 7,
        RepairRequested = 8,
        WorkshopReleased = 9,
        TripDenied = 10,
        PoliceStation = 11,
        InWorkshopAndAssigned = 12,
        Pickup = 13,
        DueForService = 14
    }
}