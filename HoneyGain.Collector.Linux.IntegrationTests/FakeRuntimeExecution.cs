using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using HoneyGain.ImageRuntime.Processes;
using HoneyGain.ImageRuntime.Runtime;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeRuntimeExecution : IRuntimeExecution
    {
        internal FakeRuntimeExecution(bool terminatedDuringStartup = false, int exitCode = 0)
        {
            IsRunning = !terminatedDuringStartup;
            ExitCode = exitCode;
            TerminatedDuringStartup = terminatedDuringStartup;
        }

        public bool IsRunning { get; private set; }

        public int ExitCode { get; private set; }

        public event EventHandler<ProcessOutputLine>? OutputLineProduced;

        public event EventHandler<int>? Terminated;

        internal bool TerminatedDuringStartup { get; }

        internal int StopCalls { get; private set; }

        public bool WaitForStartup(TimeSpan window) => TerminatedDuringStartup;

        public void Stop()
        {
            StopCalls++;
            IsRunning = false;
        }

        public void Dispose()
        {
        }

        internal void RaiseOutput(string text)
        {
            OutputLineProduced?.Invoke(this, new ProcessOutputLine(text));
        }
    }
}
