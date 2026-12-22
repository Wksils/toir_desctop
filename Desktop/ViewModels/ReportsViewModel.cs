using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.ViewModels;

public class ReportMetricRow
{
    [JsonPropertyName("blockName")] public string BlockName { get; set; } = "";
    [JsonPropertyName("metric")] public string Metric { get; set; } = "";
    [JsonPropertyName("val")] public decimal Val { get; set; }
}

public class PdfLinkResponse
{
    [JsonPropertyName("downloadUrl")] public string DownloadUrl { get; set; } = "";
}

public partial class ReportsViewModel : ViewModelBase
{
    [ObservableProperty] private LookupItem? _selectedWorkshop;
    [ObservableProperty] private DateTimeOffset? _dateFrom = DateTimeOffset.Now.AddDays(-30);
    [ObservableProperty] private DateTimeOffset? _dateTo = DateTimeOffset.Now;

    public ObservableCollection<LookupItem> Workshops { get; } = [];
    public ObservableCollection<ReportMetricRow> Rows { get; } = [];

    public ReportsViewModel() => _ = InitAsync();

    private async Task InitAsync()
    {
        try
        {
            var ws = await ApiService.Instance.GetAsync<List<LookupItem>>("api/Lookups/workshops");
            Workshops.Clear();
            foreach (var w in ws) Workshops.Add(w);
            if (Workshops.Count > 0)
            {
                SelectedWorkshop = Workshops[0];
                await LoadReportAsync();
            }
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }

    [RelayCommand]
    private async Task LoadReportAsync()
    {
        if (SelectedWorkshop is null) return;
        try
        {
            var from = DateOnly.FromDateTime((DateFrom ?? DateTimeOffset.Now.AddDays(-30)).DateTime).ToString("yyyy-MM-dd");
            var to = DateOnly.FromDateTime((DateTo ?? DateTimeOffset.Now).DateTime).ToString("yyyy-MM-dd");

            var data = await ApiService.Instance.GetAsync<List<ReportMetricRow>>(
                $"api/Analytics/workshop-report?workshopId={SelectedWorkshop.Id}&from={from}&to={to}");

            Rows.Clear();
            foreach (var r in data) Rows.Add(r);
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }

    [RelayCommand]
    private async Task ExportPdfAsync()
    {
        if (SelectedWorkshop is null) return;
        try
        {
            var from = DateOnly.FromDateTime((DateFrom ?? DateTimeOffset.Now.AddDays(-30)).DateTime).ToString("yyyy-MM-dd");
            var to = DateOnly.FromDateTime((DateTo ?? DateTimeOffset.Now).DateTime).ToString("yyyy-MM-dd");

            // Получаем временную ссылку на 15 сек и сразу скачиваем PDF
            var linkObj = await ApiService.Instance.PostAsync<PdfLinkResponse>(
                $"api/Export/workshop-report/link?workshopId={SelectedWorkshop.Id}&from={from}&to={to}");

            var pdfBytes = await ApiService.Instance.DownloadBytesAsync(linkObj.DownloadUrl);
            var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), $"ToirReport_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
            await File.WriteAllBytesAsync(filePath, pdfBytes);

            ShowToast($"PDF сохранён на Рабочий стол: {Path.GetFileName(filePath)}");
            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }
        catch (Exception ex) { ShowToast(ex.Message, isError: true); }
    }
}