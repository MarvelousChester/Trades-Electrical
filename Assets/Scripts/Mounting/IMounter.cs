namespace VARLab.TradesElectrical
{
    public interface IMounter
    {
        public void OnMountPreview(MountableName selectedMountable);
        public void OnMountConfirm();
        public void OnMountRedo();
    }
}
