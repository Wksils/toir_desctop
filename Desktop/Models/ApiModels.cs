using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Desktop.Models;

public class ApiResponse<T>
{
    [JsonPropertyName("success")] public bool Success { get; set; }
    [JsonPropertyName("data")] public T? Data { get; set; }
    [JsonPropertyName("message")] public string Message { get; set; } = "";
    [JsonPropertyName("error_code")] public string? ErrorCode { get; set; }
}

public class LoginResponse
{
    [JsonPropertyName("accessToken")] public string AccessToken { get; set; } = "";
    [JsonPropertyName("user")] public UserInfo User { get; set; } = new();
}

public class UserInfo
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("fullName")] public string FullName { get; set; } = "";
    [JsonPropertyName("email")] public string Email { get; set; } = "";
    [JsonPropertyName("role")] public string Role { get; set; } = "";
    [JsonPropertyName("workshopId")] public int? WorkshopId { get; set; }
    [JsonPropertyName("workshopName")] public string? WorkshopName { get; set; }
}

public class EquipmentItem
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("inventoryNumber")] public string InventoryNumber { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("model")] public string Model { get; set; } = "";
    [JsonPropertyName("serialNumber")] public string SerialNumber { get; set; } = "";
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("workshopName")] public string? WorkshopName { get; set; }
}

public class WorkOrderItem
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("number")] public string Number { get; set; } = "";
    [JsonPropertyName("type")] public string Type { get; set; } = "";
    [JsonPropertyName("priority")] public string Priority { get; set; } = "";
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("description")] public string Description { get; set; } = "";
    [JsonPropertyName("equipmentName")] public string EquipmentName { get; set; } = "";
    [JsonPropertyName("equipmentInventory")] public string EquipmentInventory { get; set; } = "";
    [JsonPropertyName("crewName")] public string? CrewName { get; set; }
    [JsonPropertyName("plannedEnd")] public DateTime? PlannedEnd { get; set; }
    [JsonPropertyName("downtimeHours")] public decimal? DowntimeHours { get; set; }
}

public class ScheduleItem
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("equipmentName")] public string EquipmentName { get; set; } = "";
    [JsonPropertyName("equipmentInventory")] public string EquipmentInventory { get; set; } = "";
    [JsonPropertyName("maintenanceCode")] public string MaintenanceCode { get; set; } = "";
    [JsonPropertyName("maintenanceName")] public string MaintenanceName { get; set; } = "";
    [JsonPropertyName("plannedDate")] public DateOnly PlannedDate { get; set; }
    [JsonPropertyName("isOverdue")] public bool IsOverdue { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("crewName")] public string? CrewName { get; set; }
}

public class LookupItem
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("code")] public string? Code { get; set; }
}