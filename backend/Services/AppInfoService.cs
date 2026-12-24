namespace Antrakt.Services;
public sealed class AppInfoService : IAppInfoService
{
    public object GetInfo(string environment) => new {name="Антракт API",environment,version="1.0.0"};
}
