namespace MaintenanceBoard.Api.Models;

public sealed record RepairItem(int Id, string Title, bool IsFixed = false);
