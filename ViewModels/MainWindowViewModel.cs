using System;
using System.Collections.ObjectModel;
using System.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CalculatorJournal.Models;
using CalculatorJournal.Services;

namespace CalculatorJournal.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly DatabaseService _db = new();

    [ObservableProperty]
    private string input;

    [ObservableProperty]
    private string result;

    public ObservableCollection<CalculationRecord> History { get; }
        = new();

    public MainWindowViewModel()
    {
        foreach (var item in _db.GetAll())
            History.Add(item);
    }

    [RelayCommand]
    private void Calculate()
    {
        try
        {
            var dt = new DataTable();
            var value = dt.Compute(Input, "");

            Result = value.ToString();

            _db.Save(Input, Result);

            History.Add(new CalculationRecord
            {
                Expression = Input,
                Result = Result
            });
        }
        catch
        {
            Result = "Помилка обчислення!";
        }
    }
}