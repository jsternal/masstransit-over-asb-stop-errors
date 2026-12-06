namespace Sample.Legacy
{
    // Superseded by the REST API; kept until the last caller is gone.
    public class TankExport
    {
        public string ToCsvLine(int tankId, string serialNumber)
        {
            return tankId + "," + serialNumber;
        }
    }
}
