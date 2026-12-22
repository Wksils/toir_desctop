using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.ViewModels;

public class StatusSummaryDto
{
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("count")] public int Count { get; set; }
}

public partial class DashboardViewModel : ViewModelBase
{
    private readonly DispatcherTimer _refreshTimer;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private int _equipmentInWork;
    [ObservableProperty] private int _equipmentInRepair;
    [ObservableProperty] private int _activeOrdersCount;
    [ObservableProperty] private int _overdueMaintenanceCount;
    [ObservableProperty] private string _lastUpdatedText = "";

    public ObservableCollection<WorkOrderItem> ActiveOrders { get; } = [];
    public ObservableCollection<ScheduleItem> UpcomingAndOverdueSchedule { get; } = [];

    public DashboardViewModel()
    {
        _ = LoadDataAsync();

        _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(60) };
        _refreshTimer.Tick += async (_, _) => await LoadDataAsync();
        _refreshTimer.Start();
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var summary = await ApiService.Instance.GetAsync<List<StatusSummaryDto>>("api/Equipment/summary");
            EquipmentInWork = summary.FirstOrDefault(x => x.Status == "в работе")?.Count ?? 0;
            EquipmentInRepair = summary.FirstOrDefault(x => x.Status == "в ремонте")?.Count ?? 0;

            var orders = await ApiService.Instance.GetAsync<List<WorkOrderItem>>("api/work-orders");
            var active = orders.Where(o => o.Status != "закрыта" && o.Status != "отменена").ToList();
            ActiveOrdersCount = active.Count;

            ActiveOrders.Clear();
            foreach (var item in active.Take(10))
                ActiveOrders.Add(item);

            var schedule = await ApiService.Instance.GetAsync<List<ScheduleItem>>("api/schedule?upcomingDays=14");
            var overdue = await ApiService.Instance.GetAsync<List<ScheduleItem>>("api/schedule?onlyOverdue=true");

            OverdueMaintenanceCount = overdue.Count;

            UpcomingAndOverdueSchedule.Clear();
            foreach (var s in overdue.Concat(schedule).DistinctBy(x => x.Id).Take(10))
                UpcomingAndOverdueSchedule.Add(s);

            LastUpdatedText = $"Обновлено: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, isError: true);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void GoToCreateOrder() => Shell?.Navigate("orders");
}