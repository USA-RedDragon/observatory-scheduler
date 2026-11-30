using NINA.Core.Model;
using NINA.Equipment.Interfaces.Mediator;
using NINA.Plugin.TargetScheduler.Shared.Utility;
using NINA.Sequencer.SequenceItem;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NINA.Plugin.TargetScheduler.Sequencer {

    /// <summary>
    /// Turns the rotator to a sky position angle by its synced offset, without a plate solve. Used where a solve
    /// cannot work, such as a field with the Moon in it.
    /// </summary>
    public class PlanRotateSky : SequenceItem {
        private readonly IRotatorMediator rotatorMediator;
        private readonly float positionAngle;

        public PlanRotateSky(IRotatorMediator rotatorMediator, double positionAngle) {
            this.rotatorMediator = rotatorMediator;
            this.positionAngle = (float)positionAngle;
        }

        public override async Task Execute(IProgress<ApplicationStatus> progress, CancellationToken token) {
            if (!rotatorMediator.GetInfo().Connected) {
                TSLogger.Warning("rotate without a solve: the rotator is not connected");
                return;
            }
            float target = rotatorMediator.GetTargetPosition(positionAngle);
            TSLogger.Info($"rotate without a solve: moving the rotator to sky angle {target:0.0}° from {rotatorMediator.GetInfo().Position:0.0}°");
            await rotatorMediator.Move(target, token);
        }

        public override object Clone() {
            throw new NotImplementedException();
        }
    }
}
