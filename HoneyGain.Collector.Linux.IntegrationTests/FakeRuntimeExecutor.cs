using HoneyGain.ImageRuntime.Runtime;

namespace HoneyGain.Collector.Linux.IntegrationTests
{
    internal sealed class FakeRuntimeExecutor : IRuntimeExecutor
    {
        private readonly IRuntimeExecution execution;

        internal FakeRuntimeExecutor(IRuntimeExecution execution)
        {
            this.execution = execution;
        }

        public string Description => "fake";

        internal int Calls { get; private set; }

        internal RuntimeLaunchPlan? LastPlan { get; private set; }

        public IRuntimeExecution Start(RuntimeLaunchPlan plan)
        {
            Calls++;
            LastPlan = plan;

            return execution;
        }
    }
}
