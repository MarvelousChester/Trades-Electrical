using System;

namespace VARLab.TradesElectrical
{
    [Serializable]
    public struct CameraConfigPerTask
    {
        public UserTask task;
        public CameraSettings cameraSettings;

        public CameraConfigPerTask(UserTask task)
        {
            this.task = task;
            cameraSettings = new CameraSettings(null, 1f);
        }
    }
}
