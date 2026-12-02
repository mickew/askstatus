using Askstatus.Sdk.Identity;
using Askstatus.Sdk.PowerDevices;
using Askstatus.Sdk.Sensors;
using Askstatus.Sdk.System;
using Askstatus.Sdk.Users;
using Refit;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Askstatus.Sdk;
public sealed class AskstatusApiService
{
    public AskstatusApiService(HttpClient httpClient)
    {
        var jsonSerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };
        jsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        var contentSerializer = new SystemTextJsonContentSerializer(jsonSerializerOptions);
        //var contentSerializer = new NewtonsoftJsonContentSerializer();
        IdentityApi = RestService.ForGenerated<IIdentityApi>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        UserAPI = RestService.ForGenerated<IUserAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        RoleAPI = RestService.ForGenerated<IRoleAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        PowerDeviceAPI = RestService.ForGenerated<IPowerDeviceAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        DeviceDiscoverAPI = RestService.ForGenerated<IDeviceDiscoverAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        SystemAPI = RestService.ForGenerated<ISystemAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        SensorDiscoverAPI = RestService.ForGenerated<ISensorDiscoverAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });

        SensorAPI = RestService.ForGenerated<ISensorAPI>(httpClient, new RefitSettings
        {
            ContentSerializer = contentSerializer
        });
    }

    public IIdentityApi IdentityApi { get; private set; }

    public IUserAPI UserAPI { get; private set; }

    public IRoleAPI RoleAPI { get; private set; }

    public IPowerDeviceAPI PowerDeviceAPI { get; private set; }

    public IDeviceDiscoverAPI DeviceDiscoverAPI { get; private set; }

    public ISystemAPI SystemAPI { get; private set; }

    public ISensorDiscoverAPI SensorDiscoverAPI { get; private set; }

    public ISensorAPI SensorAPI { get; private set; }
}
