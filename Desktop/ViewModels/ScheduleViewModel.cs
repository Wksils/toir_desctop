using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.ViewModels;

public partial class ScheduleViewModel : ViewModelBase
{
    [ObservableProperty] private bool _onlyOverdue;
    [ObservableProperty] private ScheduleItem? _selectedSchedule;

    public ObservableCollection<ScheduleItem> Items { get; } = [];

    public ScheduleViewModel() => _ = LoadAsync();

    partial void OnOnlyOverdueChanged(bool value) => _ = LoadAsync();

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var list = await ApiService.Instance.GetAsync<List<ScheduleItem>>($"api/schedule?onlyOverdue={OnlyOverdue}");
            Items.Clear();
            foreach (var s in list) Items.Add(s);
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }

    [RelayCommand]
    private async Task CreateWorkOrderFromSelectedAsync()
    {
        if (SelectedSchedule is null)
        {
            ShowToast("Выберите запись в графике ТО.", isError: true);
            return;
        }

        try
        {
            await ApiService.Instance.PostAsync<object>($"api/schedule/{SelectedSchedule.Id}/create-work-order");
            ShowToast("Заявка по графику ТО успешно создана!");
            await LoadAsync();
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }
}