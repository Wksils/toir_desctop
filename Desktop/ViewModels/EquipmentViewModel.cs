using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.ViewModels;

public partial class EquipmentViewModel : ViewModelBase
{
    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private string _selectedStatus = "Все";
    [ObservableProperty] private EquipmentItem? _selectedItem;
    [ObservableProperty] private bool _isCreatePanelOpen;

    // Поля формы создания
    [ObservableProperty] private string _newInvNumber = "";
    [ObservableProperty] private string _newName = "";
    [ObservableProperty] private string _newModel = "";
    [ObservableProperty] private string _newSerial = "";
    [ObservableProperty] private DateTimeOffset? _newCommissionedAt = DateTimeOffset.Now;
    [ObservableProperty] private LookupItem? _selectedWorkshop;

    public ObservableCollection<EquipmentItem> Items { get; } = [];
    public ObservableCollection<LookupItem> Workshops { get; } = [];
    public List<string> StatusFilters { get; } = ["Все", "в работе", "в ремонте", "в простое", "выведено из эксплуатации"];

    public EquipmentViewModel()
    {
        _ = InitAsync();
    }

    private async Task InitAsync()
    {
        try
        {
            var ws = await ApiService.Instance.GetAsync<List<LookupItem>>("api/Lookups/workshops");
            Workshops.Clear();
            foreach (var w in ws) Workshops.Add(w);
            if (Workshops.Count > 0) SelectedWorkshop = Workshops[0];
        }
        catch { /* Игнорируем, если справочник недоступен */ }

        await LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var url = $"api/Equipment?search={Uri.EscapeDataString(SearchText ?? "")}";
            if (SelectedStatus != "Все")
                url += $"&status={Uri.EscapeDataString(SelectedStatus)}";

            var list = await ApiService.Instance.GetAsync<List<EquipmentItem>>(url);
            Items.Clear();
            foreach (var item in list) Items.Add(item);
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, isError: true);
        }
    }

    [RelayCommand]
    private void ToggleCreatePanel() => IsCreatePanelOpen = !IsCreatePanelOpen;

    [RelayCommand]
    private async Task CreateAsync()
    {
        if (string.IsNullOrWhiteSpace(NewInvNumber) || string.IsNullOrWhiteSpace(NewName) ||
            string.IsNullOrWhiteSpace(NewModel) || string.IsNullOrWhiteSpace(NewSerial) || SelectedWorkshop is null)
        {
            ShowToast("Заполните все обязательные поля оборудования.", isError: true);
            return;
        }

        try
        {
            var payload = new
            {
                inventoryNumber = NewInvNumber.Trim(),
                name = NewName.Trim(),
                model = NewModel.Trim(),
                serialNumber = NewSerial.Trim(),
                commissionedAt = DateOnly.FromDateTime((NewCommissionedAt ?? DateTimeOffset.Now).DateTime),
                workshopId = SelectedWorkshop.Id,
                status = "в работе"
            };

            await ApiService.Instance.PostAsync<object>("api/Equipment", payload);
            ShowToast("Оборудование успешно добавлено!");
            IsCreatePanelOpen = false;
            NewInvNumber = NewName = NewModel = NewSerial = "";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, isError: true);
        }
    }
}