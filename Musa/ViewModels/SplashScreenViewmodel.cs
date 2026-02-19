using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Linq;
using Musa.Abstractions;

namespace Musa.ViewModels;

public class SplashViewModel : ViewModelBase
{
    private readonly Action<InputTypeViewModel> _sAct;
    private readonly IPersistenceProvider _pp;
    public IEnumerable<InputTypeViewModel> InputTypes { get; } = InputTypeViewModel.GetAll();
    public InputTypeViewModel SelIn { get; set; }
    public ICommand StartCommand { get; }

    public SplashViewModel(Action<InputTypeViewModel> sa, IPersistenceProvider pp)
    {
        _sAct = sa ?? throw new ArgumentNullException(nameof(sa));
        _pp = pp;

        var pInp = GetPinp();

        SelIn = InputTypes.First(t => t.Type == pInp);
        StartCommand = new RelayCommand(Start);
    }

    private InputType GetPinp()
    {
        var preference = _pp.Load();

        return preference?.InputMode ?? InputType.OnScreen;
    }

    private void Start()
    {
        _sAct(SelIn);
    }
}