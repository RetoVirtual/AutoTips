using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using Exiled.Events.Features;
using MEC;

namespace RetoAutoTips
{
    public class Plugin : Plugin<Config>
    {
        public override string Name { get { return "RetoAutoTips"; } }
        public override string Author { get { return "Reto Virtual (BillyDman)"; } }
        public override Version Version { get { return new Version(1, 0, 0); } }

        private CustomEventHandler _roundStartedHandler;
        private CustomEventHandler<RoundEndedEventArgs> _roundEndedHandler;
        private CoroutineHandle _tipCoroutine;
        private int _currentIndex = 0;
        private Random _random = new Random();

        public override void OnEnabled()
        {
            _roundStartedHandler = new CustomEventHandler(OnRoundStarted);
            _roundEndedHandler = new CustomEventHandler<RoundEndedEventArgs>(OnRoundEnded);

            Exiled.Events.Handlers.Server.RoundStarted += _roundStartedHandler;
            Exiled.Events.Handlers.Server.RoundEnded += _roundEndedHandler;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Timing.KillCoroutines(_tipCoroutine);

            Exiled.Events.Handlers.Server.RoundStarted -= _roundStartedHandler;
            Exiled.Events.Handlers.Server.RoundEnded -= _roundEndedHandler;

            base.OnDisabled();
        }

        private void OnRoundStarted()
        {
            Timing.KillCoroutines(_tipCoroutine);
            _currentIndex = 0;
            _tipCoroutine = Timing.RunCoroutine(TipLoop());
        }

        private void OnRoundEnded(RoundEndedEventArgs ev)
        {
            Timing.KillCoroutines(_tipCoroutine);
        }

        private IEnumerator<float> TipLoop()
        {
            while (Round.IsStarted)
            {
                yield return Timing.WaitForSeconds(Config.IntervalSeconds);

                if (!Round.IsStarted || Config.Messages == null || Config.Messages.Count == 0)
                    yield break;

                string tipText;
                if (Config.RandomOrder)
                {
                    tipText = Config.Messages[_random.Next(Config.Messages.Count)];
                }
                else
                {
                    if (_currentIndex >= Config.Messages.Count)
                        _currentIndex = 0;
                    tipText = Config.Messages[_currentIndex];
                    _currentIndex++;
                }

                string formattedMessage = "<size=18>" + Config.Header + "\n" + tipText + "</size>";
                Map.Broadcast((ushort)Config.BroadcastDuration, formattedMessage);
            }
        }
    }

    public class Config : Exiled.API.Interfaces.IConfig
    {
        private bool _isEnabled = true;
        private bool _debug = false;
        private float _intervalSeconds = 180f;
        private int _broadcastDuration = 8;
        private bool _randomOrder = false;
        private string _header = "<b><color=#FFFFFF>R</color><color=#E62E2D>V</color> <color=#FFD700>[ RETO VIRTUAL - TIP ]</color></b>";
        private List<string> _messages = new List<string>
        {
            "<color=#CCCCCC>Want a custom nickname? Press</color> <b>ESC -> Settings -> Server</b> <color=#CCCCCC>to change it!</color>",
            "<color=#CCCCCC>Join the Reto Virtual Discord community:</color> <color=#5865F2><b>https://discord.gg</b></color>",
            "<color=#CCCCCC>Tip: You don't need to hold your keycard in hand to open doors, lockers, or generators!</color>",
            "<color=#CCCCCC>Found a bug or have a suggestion? Contact</color> <b>BillyDman</b> <color=#CCCCCC>on our Discord!</color>"
        };

        public bool IsEnabled { get { return _isEnabled; } set { _isEnabled = value; } }
        public bool Debug { get { return _debug; } set { _debug = value; } }
        public float IntervalSeconds { get { return _intervalSeconds; } set { _intervalSeconds = value; } }
        public int BroadcastDuration { get { return _broadcastDuration; } set { _broadcastDuration = value; } }
        public bool RandomOrder { get { return _randomOrder; } set { _randomOrder = value; } }
        public string Header { get { return _header; } set { _header = value; } }
        public List<string> Messages { get { return _messages; } set { _messages = value; } }
    }
}
