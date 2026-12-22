using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.ViewModels;

public partial class WorkOrdersViewModel : ViewModelBase
{
    [ObservableProperty] private string _selectedStatus = "Все";
    [ObservableProperty] private WorkOrderItem? _selectedOrder;

    // Панель создания заявки
    [ObservableProperty] private bool _isCreateOpen;
    [ObservableProperty] private string _newType = "аварийная";
    [ObservableProperty] private string _newPriority = "высокий";
    [ObservableProperty] private string _newDescription = "";
    [ObservableProperty] private string _newFailureReason = "";
    [ObservableProperty] private EquipmentItem? _selectedEquipment;
    [ObservableProperty] private LookupItem? _selectedCrewForCreate;

    // Панель завершения со списанием материала
    [ObservableProperty] private bool _isCompleteOpen;
    [ObservableProperty] private string _completionReport = "";
    [ObservableProperty] private LookupItem? _selectedMaterial;
    [ObservableProperty] private decimal _materialQty = 1;

    public ObservableCollection<WorkOrderItem> Orders { get; } = [];
    public ObservableCollection<EquipmentItem> Equipments { get; } = [];
    public ObservableCollection<LookupItem> Crews { get; } = [];
    public ObservableCollection<LookupItem> Materials { get; } = [];

    public List<string> StatusFilters { get; } = ["Все", "создана", "назначена", "в работе", "ожидает материалов", "выполнена", "закрыта", "отменена"];
    public List<string> OrderTypes { get; } = ["аварийная", "текущая", "плановая"];
    public List<string> Priorities { get; } = ["низкий", "средний", "высокий", "критический"];

    public WorkOrdersViewModel()
    {
        _ = InitAsync();
    }

    private async Task InitAsync()
    {
        try
        {
            var eqs = await ApiService.Instance.GetAsync<List<EquipmentItem>>("api/Equipment");
            Equipments.Clear();
            foreach (var e in eqs) Equipments.Add(e);
            if (Equipments.Count > 0) SelectedEquipment = Equipments[0];

            var crews = await ApiService.Instance.GetAsync<List<LookupItem>>("api/Lookups/crews");
            Crews.Clear();
            foreach (var c in crews) Crews.Add(c);
            if (Crews.Count > 0) SelectedCrewForCreate = Crews[0];

            var mats = await ApiService.Instance.GetAsync<List<LookupItem>>("api/Lookups/materials");
            Materials.Clear();
            foreach (var m in mats) Materials.Add(m);
        }
        catch { /* Справочники догрузятся при обновлении */ }

        await LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var url = "api/work-orders";
            if (SelectedStatus != "Все")
                url += $"?status={Uri.EscapeDataString(SelectedStatus)}";

            var list = await ApiService.Instance.GetAsync<List<WorkOrderItem>>(url);
            Orders.Clear();
            foreach (var o in list) Orders.Add(o);
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, isError: true);
        }
    }

    [RelayCommand]
    private void ToggleCreate()
    {
        IsCreateOpen = !IsCreateOpen;
        IsCompleteOpen = false;
    }

    [RelayCommand]
    private void ToggleComplete()
    {
        if (SelectedOrder is null)
        {
            ShowToast("Выберите заявку в таблице.", isError: true);
            return;
        }
        IsCompleteOpen = !IsCompleteOpen;
        IsCreateOpen = false;
    }

    [RelayCommand]
    private async Task CreateOrderAsync()
    {
        if (SelectedEquipment is null || string.IsNullOrWhiteSpace(NewDescription))
        {
            ShowToast("Выберите оборудование и заполните описание.", isError: true);
            return;
        }

        if (NewType == "аварийная" && string.IsNullOrWhiteSpace(NewFailureReason))
        {
            ShowToast("Для аварийной заявки укажите причину отказа.", isError: true);
            return;
        }

        try
        {
            var now = DateTime.UtcNow;
            var payload = new
            {
                type = NewType,
                priority = NewPriority,
                description = NewDescription.Trim(),
                failureReason = string.IsNullOrWhiteSpace(NewFailureReason) ? null : NewFailureReason.Trim(),
                equipmentId = SelectedEquipment.Id,
                crewId = SelectedCrewForCreate?.Id,
                plannedStart = SelectedCrewForCreate is not null ? now.AddMinutes(5) : (DateTime?)null,
                plannedEnd = SelectedCrewForCreate is not null ? now.AddHours(4) : (DateTime?)null
            };

            await ApiService.Instance.PostAsync<object>("api/work-orders", payload);
            ShowToast("Заявка создана!");
            IsCreateOpen = false;
            NewDescription = NewFailureReason = "";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, isError: true);
        }
    }

    [RelayCommand]
    private async Task StartSelectedAsync()
    {
        if (SelectedOrder is null) return;
        try
        {
            await ApiService.Instance.PostAsync<object>($"api/work-orders/{SelectedOrder.Id}/start");
            ShowToast($"Заявка {SelectedOrder.Number} переведена в работу.");
            await LoadAsync();
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }

    [RelayCommand]
    private async Task CompleteSelectedAsync()
    {
        if (SelectedOrder is null || string.IsNullOrWhiteSpace(CompletionReport))
        {
            ShowToast("Заполните отчёт о выполненных работах.", isError: true);
            return;
        }

        try
        {
            var materials = SelectedMaterial is not null && MaterialQty > 0
                ? new[] { new { materialId = SelectedMaterial.Id, quantity = MaterialQty } }
                : Array.Empty<object>();

            await ApiService.Instance.PostAsync<object>(
                $"api/work-orders/{SelectedOrder.Id}/complete",
                new { completionReport = CompletionReport.Trim(), materials });

            ShowToast($"Заявка {SelectedOrder.Number} выполнена!");
            IsCompleteOpen = false;
            CompletionReport = "";
            SelectedMaterial = null;
            await LoadAsync();
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }

    [RelayCommand]
    private async Task CloseSelectedAsync()
    {
        if (SelectedOrder is null) return;
        try
        {
            await ApiService.Instance.PostAsync<object>($"api/work-orders/{SelectedOrder.Id}/close");
            ShowToast($"Заявка {SelectedOrder.Number} закрыта.");
            await LoadAsync();
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }
}