using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.Threading;
using Musa.Core;
using Musa.Interop;

namespace Musa.Components;

public interface IKeyboardSink
{
    void SendInput(char value);
}

public class KeyboardSink : IKeyboardSink
{
    public const int IK = 1;
    public const uint EXT = 0x0001;
    public const uint RL = 0x0002;
    public const uint UC = 0x0004;
    public const uint SC = 0x0008;
    public const uint KD = 0x0000;
    public const int BK = 0x08;

    [DllImport("user32.dll", SetLastError = true)]
    public static extern uint SendInput(uint nInputs, Input[] pInputs, int cbSize);

    public static void Send(Input input)
        => SendInput(new[] {input});

    public static void SendInput(Input[] inputs)
    {
        SendInput((uint)inputs.Length, inputs, Input.Size);
    }

    public void SendInput(char value)
    {
        if (WinApi.IsFg())
        {
            return;
        }

        var inputSequence = GetSq(value);

        var pause = false;
        foreach (var item in inputSequence)
        {
            if (pause)
            {
                Thread.Sleep(10);
            }
            
            Send(item);            
            pause = true;
        }
    }

    private IEnumerable<Input> GetSq(char value)
    {
        var input = new Input();
        input.U.ki.time = 0;
        input.U.ki.dwExtraInfo = IntPtr.Zero;
        input.type = IK;

        const char backspace = (char)8;
        if (value == MusaCharacters.BsC || value == backspace)
        {
            
            input.U.ki.dwFlags = KD;
            input.U.ki.wVk = (ushort)Keys.Back;
            yield return input;

            input.U.ki.dwFlags = RL;
            yield return input;
        }
        else if (value is '\n' or '\r')
        {
            input.U.ki.dwFlags = KD;
            input.U.ki.wVk = (ushort)Keys.Enter;
            yield return input;

            input.U.ki.dwFlags = RL;
            yield return input;
        }
        else if(value == MusaCharacters.RevertC || value == MusaCharacters.EscC)
        {
            input.U.ki.dwFlags = KD;
            input.U.ki.wVk = (ushort)Keys.Escape;
            yield return input;

            input.U.ki.dwFlags = RL;
            yield return input;
        }
        else
        {
            input.U.ki.dwFlags = UC;
            input.U.ki.wScan = (ushort)value;

            yield return input;
        }
    }
    
    [StructLayout(LayoutKind.Sequential)]
    public struct Input
    {
        private static int InputSize = Marshal.SizeOf<Input>();

        public uint type;
        public InputUnion U;
        public static int Size => InputSize;
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct InputUnion
    {
        [FieldOffset(0)]
        public Mouseinput mi;
        [FieldOffset(0)]
        public Keybdinput ki;
        [FieldOffset(0)]
        public Hardwareinput hi;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Mouseinput
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Keybdinput
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Hardwareinput
    {
        public uint uMsg;
        public ushort wParamL;
        public ushort wParamH;
    }
}