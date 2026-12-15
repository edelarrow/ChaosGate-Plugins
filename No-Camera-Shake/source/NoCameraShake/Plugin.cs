using System;
using ChaosGate;

namespace NoCameraShake
{
    public sealed class Config
    {
        public bool TurnOffShake { get; set; } = true;
    }

    // Every camera shake goes through one game function, push(queue, priority, frequency, duration, mode, rng).
    // The plugin changes one 5-byte instruction in it, in memory, so that it always takes the game's own
    // "the queue has no room" exit. Nothing is queued, so nothing shakes. No caller reads the result.
    public sealed class Plugin : IChaosPlugin
    {
        // Starts 6 bytes into the function, so the search still works with the QoL mod's hook on its first bytes.
        private const string Signature =
            "41 54 56 57 55 53 48 83 EC 28 " +                     // push the rest; sub rsp, 28h
            "80 FA 02 0F 87 ?? ?? ?? ?? " +                        // priority > 2: panic
            "41 80 F8 02 0F 87 ?? ?? ?? ?? " +                     // frequency > 2: panic
            "0F B6 84 24 90 00 00 00 3C 02 0F 87 ?? ?? ?? ?? " +   // mode > 2: panic
            "44 0F B6 51 04 41 80 FA FF 74 ?? " +                  // first slot: priority, is it free?
            "44 0F B7 19 44 38 D2 7D ?? 66 45 39 D9 7D ?? " +
            "E9 ?? ?? ?? ??";                                      // no room: jump to the exit

        private const int SlotLoadAt = 0x2D; // movzx r10d, byte ptr [rcx+4]: the instruction replaced
        private const int RefuseJumpAt = 0x47; // the jump to the exit, which says where the exit is

        private static readonly byte[] SlotLoad = { 0x44, 0x0F, 0xB6, 0x51, 0x04 };
        private static readonly byte[] ExitStart = { 0x31, 0xC0, 0xEB }; // xor eax, eax; jmp short
        private static readonly byte[] ExitEnd =
        {
            // add rsp, 28h; pop everything; ret
            0x48, 0x83, 0xC4, 0x28, 0x5B, 0x5D, 0x5F, 0x5E, 0x41, 0x5C, 0x41, 0x5D, 0x41, 0x5E, 0x41, 0x5F, 0xC3,
        };

        private PluginContext _ctx = null!;
        private Config _config = new Config();
        private CodePatch? _patch;

        public bool HasSettings => true;

        public void Initialize(PluginContext context)
        {
            _ctx = context;
            _config = context.LoadConfig<Config>();
            Apply();
            if (_config.TurnOffShake && _patch == null)
                context.Notify("No Camera Shake", "This game version is not supported yet, so the camera still shakes.", NotifyKind.Warning);
        }

        public void Dispose() => Restore();

        public void DrawSettings()
        {
            var off = _config.TurnOffShake;
            if (Ui.Checkbox("Turn off camera shake", ref off))
            {
                _config.TurnOffShake = off;
                Apply();
                try { _ctx.SaveConfig(_config); }
                catch (Exception ex) { _ctx.Log.Error(ex, "settings could not be saved"); }
            }
            if (_config.TurnOffShake && _patch == null)
                Ui.TextColored(Colors.Warn, "This game version is not supported yet.");
        }

        private void Apply()
        {
            if (!_config.TurnOffShake)
            {
                Restore();
                return;
            }
            if (_patch != null)
                return;
            try
            {
                _patch = Patch();
            }
            catch (Exception ex)
            {
                _ctx.Log.Error(ex, "could not turn off camera shake");
            }
            if (_patch != null)
                _ctx.Log.Info("camera shake is off");
        }

        private void Restore()
        {
            if (_patch == null)
                return;
            _patch.Dispose();
            _patch = null;
            _ctx.Log.Info("camera shake is back to normal");
        }

        // Null when anything is not exactly as expected; the game is then left alone.
        private CodePatch? Patch()
        {
            var start = _ctx.Memory.Resolve("NoCameraShake.push.1", Signature);
            if (start == 0)
            {
                _ctx.Log.Error("the camera shake code was not found in this game version");
                return null;
            }

            var exit = Follow(start + RefuseJumpAt + 1, 4);
            if (exit <= start || exit > start + 0x400 || !Holds(exit, ExitStart) || !Holds(Follow(exit + 3, 1), ExitEnd))
            {
                _ctx.Log.Error("the camera shake code has changed in this game version");
                return null;
            }

            var site = start + SlotLoadAt;
            var jump = new byte[5];
            jump[0] = 0xE9;
            BitConverter.GetBytes((int)((long)exit - ((long)site + 5))).CopyTo(jump, 1);
            var patch = _ctx.Memory.PatchCode(site, SlotLoad, jump);
            if (patch == null)
                _ctx.Log.Error("ChaosGate refused the change to the camera shake code");
            return patch;
        }

        // Where a jump whose displacement is at this address goes. 0 when it cannot be read.
        private nint Follow(nint at, int size)
        {
            if (size == 1)
                return _ctx.Memory.Read(at, out sbyte near) ? at + 1 + near : 0;
            return _ctx.Memory.Read(at, out int far) ? at + 4 + far : 0;
        }

        private bool Holds(nint at, byte[] expected)
        {
            var now = new byte[expected.Length];
            return at != 0 && _ctx.Memory.ReadBytes(at, now) == now.Length && now.AsSpan().SequenceEqual(expected);
        }
    }
}
