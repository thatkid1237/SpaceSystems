using System.ServiceModel;

[ServiceContract]
public interface IAstroContract
{
    [OperationContract] double StarVelocity(double observed, double rest);
    [OperationContract] double StarDistance(double arcseconds);
    [OperationContract] double ToKelvin(double celsius);
    [OperationContract] double EventHorizon(double mass);
}
