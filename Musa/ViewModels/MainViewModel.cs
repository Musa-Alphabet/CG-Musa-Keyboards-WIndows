using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Musa.Core;
using Avalonia.Controls;
using AvaloniaEdit.Utils;
using System.Diagnostics;
using Avalonia.Media;
using Avalonia;
using System.Threading;
using System.Threading.Tasks;
using Musa.Utilities;
using Avalonia.Threading;
using Musa.Components;
using Musa.Interop;
using Musa.Abstractions;

namespace Musa.ViewModels;

public class MainViewModel : ViewModelBase, INotifyPropertyChanged, IDisposable
{
    private readonly IInputProviderSelector _inputProv;
    private FontFamily _inputF;
    private ObservableCollection<string> _fnm;
    private string? _sFt;

    private Dictionary<string, (string Name, int Order)> _fMap = new Dictionary<string, (string, int)>();

    private int _isDisposed = 0;

    private double _bHeight;
    private InputTypeViewModel? _inputT;
    private bool _inputS = false;

    private string _shbt;
    private bool _shBtVis = false;
    private bool _kbVis = true;

    private IKeyboardSink _extSnk = new KeyboardSink();

    private GridLength _kbRH = new GridLength(1, GridUnitType.Star);
    private const double _wInitH = 210;
    private double _wHt= _wInitH;
    private double _wOHt = _wInitH;
    private double _winCurHt = _wInitH;

    private const double _wInitW = 320;
    private double _wWt = _wInitW;

    private double? _kbHt;
    private double? _lKbHt;

    private Size _curWinHt;

    private string _pTk = "";

    private ConcurrentQueue<Action> _acts = new ConcurrentQueue<Action>();

    private System.Threading.Timer _curKClT;

    private IPersistenceProvider _pers;

    public ICommand LUCm => new RelayCommand(OnUpd);

    private void OnUpd()
    {
        HVUA();
    }

    public double KbHt
    {
        get => _kbHt ?? 0;
        set
        {
            _kbHt = value;
        }
    }

    public GridLength KbRH
    {
        get => _kbRH;
        set
        {
            if (_kbRH != value)
            {
                _kbRH = value;
                OnPropertyChanged();
            }
        }
    }

    public string SHBT
    {
        get => _shbt;
        set
        {
            if (_shbt != value)
            {
                _shbt = value;
                OnPropertyChanged(nameof(SHBT));
            }
        }
    }
    
    public bool IsKbVis
    {
        get => _kbVis;
        set
        {
            if (_kbVis != value)
            {
                _kbVis = value;
                KbRH = value ? GridLength.Star : GridLength.Auto;
                TogKbTxt();
                OnPropertyChanged(nameof(IsKbVis));

                if (value)
                {
                    Ref();
                }
            }
        }
    }

    public bool IsSHBtnVis
    {
        get => _shBtVis;
        set
        {
            if (_shBtVis != value)
            {
                _shBtVis = value;
                OnPropertyChanged(nameof(IsSHBtnVis));
            }
        }
    }

    public ICommand TgKbCm { get; }
    

    public double BHt
    {
        get => _bHeight;
        set
        {
            _bHeight = value;
            OnPropertyChanged(nameof(FSz));
        }
    }

    public double FSz => BHt != 0 ? BHt * 0.9 : 20;

    public ObservableCollection<MusaCharMetadata> KbRw { get; set; }
    public ICommand KpCm { get; set; }

    public TextOperationDelegate? CurOp { get; set; }
    public Action? SetM { get; set; }

    public RowDefinitions Rdfs { get; set; }
    public ColumnDefinitions Cdfs { get; set; }

    public FontFamily InFF
    {
        get => _inputF;
        set
        {
            _inputF = value;
            OnPropertyChanged();
        }
    }

    public IEnumerable<InputTypeViewModel> InpTp { get; } = InputTypeViewModel.GetAll();

    public ObservableCollection<string> FN
    {
        get => _fnm;
        set
        {
            _fnm = value;
            OnPropertyChanged();
        }
    }
    
    public string? SelFn
    {
        get => _sFt;
        set
        {
            if(!_fnm.Any(f => string.Equals(f, value, StringComparison.InvariantCultureIgnoreCase)))
            {
                return;
            }

            var pFn = _sFt;
            _sFt = value;
            OnPropertyChanged();
            FnChCm?.Execute(value);

            var chk = NinvC(value);
            if (NinvC(pFn) != chk)
            {
                ResSec?.Invoke(chk);
            }

            if (CanSt)
            {
                _pers.Store(v => v.FontName = value);
            }
        }
    }

    public ICommand FnChCm { get; }

    public bool CanSt { get; set; }

    public InputTypeViewModel? SelIn
    {
        get => _inputT;
        set
        {
            if (value != _inputT || !_inputS)
            {
                _inputS = true;
                _inputT = value;
                OnPropertyChanged();
                ChangeAddProv(value?.Type);
                CheckTgVis();
                if (CanSt)
                {
                    UpdMin(value);
                }                
            }
        }
    }

    public double WinW
    {
        get => _wWt;
        set => _wWt = value;
    }

    public double WinH
    {
        get => _wHt;
        set
        {
            if (value != _wHt)
            {
                _wHt = value;
                OnPropertyChanged();
            }
        }
    }

    public Size WinSz
    {
        get => _curWinHt;
        set
        {
            _winCurHt = value.Height;
            _curWinHt = value;
        }
    }

    private bool _isInpF;
    private bool _isVwAct;
    private bool _IsPopVis = false;

    public bool IsVwAct
    {
        get => _isVwAct;
        set
        {
            _isVwAct = value;
        }
    }

    public bool IsInpF
    {
        get => _isInpF;
        set
        {
            _isInpF = value;
        }
    }

    public ICommand QpCommand => new RelayCommand(OnQuit);
    public ICommand ClPopCommand => new RelayCommand(OnClPop);

    public bool IsPopVis
    {
        get => _IsPopVis;
        set
        {
            if (_IsPopVis != value)
            {
                _IsPopVis = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ClInpTCmd => new RelayCommand(OnClT);
    public ICommand ResWSzCm => new RelayCommand(OnResWSz);

    private string? _nid;

    public string? NId => _nid;

    public string CurPK
    {
        get => _curpk;
        set
        {
            if (value == _curpk) return;
            _curpk = value;
            OnPropertyChanged();
        }
    }


    public MainViewModel(IInputProviderSelector inputProv, IPersistenceProvider persProv, Action quitCb)
    {
        _curKClT = new Timer(CrKCl, null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _inputProv = inputProv;
        _pers = persProv;

        inputProv.Cb = HlK;
        inputProv.On = On;
        var b = GetTCr(NmType.None);
        IAbt(b);

        KpCm = new RelayCommand<MusaCharMetadata>(KPrs);

        FnChCm = new RelayCommand<string>(CFnt, _ => true);
        LFnts();
        var netId = IpUtils.GetNid()?.ToUpper();
        _nid = netId;

        _inputT = InpTp.FirstOrDefault(t => t.Type == InputType.OnScreen);
        TgKbCm = new RelayCommand(TogKb);
        TogKbTxt();
    }

    private void OnClT()
    {
        CurOp?.Invoke(TextOperation.ClearText);
    }

    private void OnResWSz()
    {
        _wHt = _wInitH;
        _wWt = _wInitW;
        IsKbVis = true;
        OnPropertyChanged(nameof(WinH));
        OnPropertyChanged(nameof(WinW));

        if (IsKbVis)
        {
            Ref();
        }
    }

    private void OnClPop()
    {
        IsPopVis = false;
    }

    private void OnQuit()
    {

    }

    private void TogKb()
    {
        CheckVis(true);
    }

    private void ChangeAddProv(InputType? it)
    {
        if (it == null)
        {
            return;
        }

        _inputProv.Select(it.Value);
        _pers.Store(c => c.InputMode = it.Value);
    }

    private void TogKbTxt()
    {
        SHBT = IsKbVis ? "Hide Keyboard" : "Show Keyboard";
    }

    private void UpdMin(InputTypeViewModel? nm)
    {
        if (nm?.Type is not null and not InputType.OnScreen and not InputType.Remote)
        {
            DelMin();
        }
    }

    private void DelMin()
    {
        Task.Run(async () =>
        {
            await Task.Delay(1000);
            Dispatcher.UIThread.InvokeAsync(() => SetM?.Invoke());
        });
    }

    private void CheckTgVis()
    {
        _acts.Enqueue(ChKbVis);
        IsSHBtnVis = SelIn?.Type != InputType.OnScreen;
        IsPopVis = SelIn?.Type == InputType.Remote;
    }

    private void ChKbVis() => CheckVis(false);

    private void CheckVis(bool flip)
    {
        var isVis = IsKbVis;

        var mkVis = flip ? !IsKbVis : SelIn?.Type == InputType.OnScreen;

        if (isVis != mkVis)
        {
            if (isVis)
            {
                _lKbHt = _kbHt;
            }

            _acts.Enqueue(UpdSz);
            IsKbVis = mkVis;
        }
    }

    private void UpdSz()
    {
        if (!_lKbHt.HasValue)
        {
            return;
        }

        const double ep = 0;

        if (!IsKbVis)
        {
            if (_lKbHt.HasValue)
            {
                var winH2 = _winCurHt - _lKbHt.Value + ep;
                WinH = winH2;
                _wOHt = winH2;
            }
        }
        else
        {
            var ratio = _winCurHt / _wOHt;
            
            WinH = _winCurHt + (_lKbHt ?? 0D) * ratio - ep;
        }
    }

    private void HVUA()
    {
        while (_acts.TryDequeue(out var action))
        {
            Debug.WriteLine("Handled view update action.");
            action();
        }
    }
    private void LFnts()
    {
        var fm = new[]
        {
            ("Dushan Musa Alphabet", "DushanMusaAlphabet-Regular.otf"),
            ("Kraljevo Musa Alphabet", "KraljevoMusaAlphabet-Regular.otf"),
            ("Taunus Musa Ligature", "TaunusMusaLigature-Regular.otf"),
            ("Yousuf Musa Ligature", "YousufMusaLigature-Regular.otf"),
            ("Euphonal Musa Ligature","EuphonalMusaLigature-Regular.otf"),            
            ("Averroes Musa Abjad", "AverroesMusaAbjad-Regular.otf"),
            ("Njoya Musa Syllabary", "NjoyaMusaSyllabary-Regular.otf"),
            ("Kaleb Musa Abugida", "KalebMusaAbugida-Regular.otf"),
            ("Ramanujan Musa Akshara", "RamanujanMusaAkshara-Regular.otf"),
            ("Zhouhei Musa Fangzi", "ZhouheiMusaFangzi-Regular.otf"),
            ("Kunming Musa Fangzi", "KunmingMusaFangzi-Regular.otf"),
            ("Wangkai Musa Fangzi", "WangkaiMusaFangzi-Regular.otf"),
            ("Sejong Musa Block","SejongMusaBlock-Regular.otf"),
            ("Yasuhiro Musa Kana", "YasuhiroMusaKana-Regular.otf"),
            ("Hentrax Musa Element", "HentraxMusaElement-Regular.otf")
        };


        _fMap = fm.Select((m, i) => (m, i)).ToDictionary(m => m.m.Item1, m => (m.m.Item2, m.i));

        FN = new ObservableCollection<string>(_fMap.OrderBy(m => m.Value.Order).Select(f => f.Key).ToList());
        SelFn = FN.FirstOrDefault();
    }

    private void CFnt(string? fnm)
    {
        if(fnm == null || !_fMap.TryGetValue(fnm, out var fi))
        {
            return;
        }

        var (fn, _) = fi;
        var ffm = new FontFamily(new Uri($"avares://MusaKeyboards/Assets/Fonts/"), $"{fn}#{fnm}");
        
        InFF = ffm;
    }

    private void IAbt(IEnumerable<MusaCharMetadata> chars)
    {
        var totalRows = chars.Max(c => c.Row)+1;
        var totalCols = chars.Max(c => c.Col) + 1;

        Rdfs = new RowDefinitions();
        Rdfs.AddRange(Enumerable.Range(0, totalRows).Select(v => new RowDefinition(1, GridUnitType.Star)));

        Cdfs = new ColumnDefinitions();
        Cdfs.AddRange(Enumerable.Range(0, totalCols).Select(v => new ColumnDefinition(1, GridUnitType.Star)));
        KbRw = new ObservableCollection<MusaCharMetadata>(chars);
    }

    private IEnumerable<MusaCharMetadata> GetTCr(NmType mode)
    {
        var rows = new[]
        {
            Enumerable.Range(0, 9).Select((v, i) => MusaCharMetadata.Create(v, 0, i, mode, true)).ToArray(),
            Enumerable.Range(9, 9).Select((v, i) => MusaCharMetadata.Create(v, 1, i, mode, true)).ToArray(),
            Enumerable.Range(18, 9).Select((v, i) => MusaCharMetadata.Create(v, 2, i, mode, true)).ToArray()
        };

        var b = rows.SelectMany(r => r).ToList();

        SnmK(b, mode);

        return CKs(b, mode, true);
    }

    private void SnmK(IEnumerable<MusaCharMetadata> keys, NmType mode)
    {
        if (mode == NmType.None)
        {
            return;
        }
        
        var id = mode == NmType.H ? MusaCharacters.NumHiK : MusaCharacters.NumLK;
        var key = keys.FirstOrDefault(k => k.KbId == id);

        key.DisText = mode == NmType.H ? "⬒" : "⬓";
    }

    private IEnumerable<MusaCharMetadata> CKs(IEnumerable<MusaCharMetadata> set, NmType nm, bool fl)
    {
        var ink = AdInK(set, nm, fl).ToList();
        FIdK(ink);

        return ink.ToList();
    }

    private void FIdK(IEnumerable<MusaCharMetadata> set)
    {
        var sets =
            set
                .GroupBy(s => s.ActText)
                .Where(g => g.Key != string.Empty && g.Count() > 1)
                .SelectMany(g =>
                    g.GroupBy(v => v.Col)
                        .Select(sg =>
                            sg.OrderBy(g => g.Row)
                            .Select((v, i) => (Affinity: v.Row - i, v, i))
                            .GroupBy(r => r.Affinity)
                            .Where(sg => sg.Count() > 1)
                        )
                        .SelectMany(g => g)
                ).ToList();

        foreach (var mst in sets)
        {
            foreach (var sg in mst)
            {
                if (sg.i == 0)
                {
                    sg.v.RSpn = mst.Count();
                    continue;
                }

                sg.v.IsHid = true;
            }
        }
    }

    private IEnumerable<MusaCharMetadata> AdInK(IEnumerable<MusaCharMetadata> set, NmType numericMode, bool firstLevel)
    {
        return set.Concat(
            new []{
                MusaCharMetadata.Create('×',  (firstLevel ? MusaCharacters.BsC : MusaCharacters.RevertC).ToString(), 27, 0, 9, m => CInvK(m, numericMode)),
                MusaCharMetadata.Create( '+', "\n", 28, 1, 9, m => CInvK(m, numericMode)),
                MusaCharMetadata.Create( '+', "\n", 29, 2, 9, m => CInvK(m, numericMode))
            }
        );
    }

    private void CInvK(MusaCharMetadata m, NmType numericMode)
    {
        m.Nm = numericMode;
        m.FzSzMd = 1.4;
        m.FgClr = "#080000";
        m.BgClr = "White";
        m.IsBold = true;
    }

    private void SCKT()
    {
        CurPK = "X";
        lock (_curKClT)
        {
            _curKClT.Change(TimeSpan.FromMilliseconds(500), Timeout.InfiniteTimeSpan);
        }
    }

    private void CCKT()
    {
        lock (_curKClT)
        {
            _curKClT.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        }
    }

    private void CrKCl(object? state)
    {
        CurPK = _pTk;
    }

    private void RsCurK_T(string value = "")
    {
        CurPK = _pTk = value;
        CCKT();
    }

    private bool NInvCpCh()
        => NinvC(SelFn);


    private bool NinvC(string? fontName)
    {
        _fMap.TryGetValue(fontName ?? "", out var font);

        return !(font.Name?.Contains("Element", StringComparison.InvariantCultureIgnoreCase) ?? font.Name?.Contains("Partiture", StringComparison.InvariantCultureIgnoreCase) ?? false);
    }

    private void UChr(string trg, NmType nmM, Keys? hKc = null)
    {
        if (!string.IsNullOrEmpty(trg))
        {
            if (nmM == NmType.None)
            {
                var value = (int)trg.First();
                const int spCYa = 57345;

                var spCOv = (hKc == Keys.Space && value == spCYa && SelIn?.Type == InputType.Overlay);

                var sourceIndex = Array.IndexOf(MusaCharacters.ParKeyT, value);

                if (sourceIndex > -1 && !spCOv)
                {
                    RsCurK_T(trg.ToString());
                    SSlv(sourceIndex, NInvCpCh());
                    return;
                }

                if (spCOv)
                {
                    trg = "\uE040";
                }
            }

            foreach (var cv in trg)
            {
                SendToEx(cv);
            }

            if (trg == MusaCharacters.RevertC.ToString())
            {
            }
            else if (trg == MusaCharacters.EscC.ToString())
            {
            }
            else
            {
                ITxt(trg);
            }
        }

        KbRs(GetTCr(nmM), true);
    }

    private void SendToEx(char triggered)
    {
        _extSnk.SendInput(triggered);
    }

    private void HlK(IInputKey ik)
    {
        ik.Handle(DisInsTx, Handle);
    }

    private void On()
    {
        Dispatcher.UIThread.InvokeAsync(() =>
        {
            IsPopVis = false;
        });
        DelMin();
    }

    private void Ref()
    {
        var buffer = new MusaCharMetadata[KbRw.Count];
        KbRw.CopyTo(buffer, 0);
        KbRw.Clear();

        Task.Run(() => { Thread.Sleep(50); KbRw.AddRange(buffer); });
    }

    private void Handle(MappedKey? kcm)
    {
        if (kcm?.Key == null)
        {
            return;
        }

        if (NdDsp(() => Handle(kcm)))
        {
            return;
        }

        var kbid = kcm.KbId;

        var md = KbRw.FirstOrDefault(keyMeta => keyMeta.KbId == kbid);

        if (md != null)
        {
            Onkpr(md, kcm.Key);
        }
        else if(kcm.Key == Keys.Escape)
        {
            KbRs(GetTCr(NmType.None), true);
        }
    }

    private void DisInsTx(string? text)
    {
        if (text == null)
        {
            return;
        }

        Dispatcher.UIThread.InvokeAsync(() =>
        {
            UChr(text, NmType.None);
        });
    }
    private string _curpk;


    private void ITxt(string value)
    {
        if (value == MusaCharacters.BsC.ToString())
        {
            CurOp?.Invoke(TextOperation.Backspace);
            return;
        }

        CurOp?.Invoke(TextOperation.InsertText, value);
    }

    private Action<bool>? ResSec = null;

    private void SSlv(int si, bool cin)
    {
        var nl = Enumerable.Range(0, 27).Select(
            v =>
            {
                var c = v % 9;
                var r = v / 9;
                var md = MusaCharMetadata.CrSnd(si, v, r, c, cin);
                return md;
            }
        );

        nl = CKs(nl, NmType.None, false);
        KbRs(nl, false);
        ResSec = (bool c) => SSlv(si, c);
        return;
    }
    private void KbRs(IEnumerable<MusaCharMetadata> chs, bool cl)
    {
        ResSec = null;
        if (cl)
        {
            RsCurK_T();
        }
        
        KbRw.Clear();
        KbRw.AddRange(chs);
    }

    private void KPrs(MusaCharMetadata md)
        => Onkpr(md, null);

    private void Onkpr(MusaCharMetadata md, Keys? hkc)
    {
        if (md.DisText == "#")
        {
            KbRs(GetTCr(NmType.L), true);
            return;
        }
        else if (md.Nm != NmType.None)
        {
            var kid = md.KbId;

            if (kid is MusaCharacters.NumModExt or MusaCharacters.NumHiK or MusaCharacters.NumLK)
            {
                var nmd =
                    kid == MusaCharacters.NumModExt
                    ? NmType.None
                    : Gmod(md.KbId, md.Nm);

                KbRs(GetTCr(nmd), true);
                return;
            }
        }
        Onkprs(md.ActText, md.Nm, hkc);
    }

    private NmType Gmod(int keyId, NmType mode)
    {
        if (mode == NmType.None)
        {
            return mode;
        }

        var isHighMode = mode == NmType.H;

        mode =
            keyId == MusaCharacters.NumHiK && mode == NmType.L
                ? NmType.H
                : keyId == MusaCharacters.NumLK && isHighMode
                    ? NmType.L
        : mode;

        return mode;
    }

    private void Onkprs(string? ch, NmType nm, Keys? hkc)
    {
        if (string.IsNullOrEmpty(ch) && nm == NmType.None)
        {
            SCKT();
            return;
        }

        var v = ch;

        UChr(v, nm, hkc);
    }
    public void Dispose()
    {
        if (Interlocked.CompareExchange(ref _isDisposed, 1, 0) != 0)
        {
            return;
        }

        _curKClT?.Dispose();
    }
}