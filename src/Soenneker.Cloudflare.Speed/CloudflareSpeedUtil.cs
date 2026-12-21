using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions;
using Soenneker.Cloudflare.OpenApiClient.Models;
using Soenneker.Cloudflare.OpenApiClient.Zones.Item.Settings.Fonts;
using Soenneker.Cloudflare.OpenApiClient.Zones.Item.Settings.Item;
using Soenneker.Cloudflare.OpenApiClient.Zones.Item.Settings.Speed_brain;
using Soenneker.Cloudflare.Speed.Abstract;
using Soenneker.Cloudflare.Utils.Client.Abstract;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.ValueTask;

namespace Soenneker.Cloudflare.Speed;

/// <inheritdoc cref="ICloudflareSpeedUtil" />
public sealed class CloudflareSpeedUtil : ICloudflareSpeedUtil
{
    private static readonly Action<ILogger, string?, Exception?> _logGetSpeedBrainSettings =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Getting Speed Brain settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGetSpeedBrainSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error getting Speed Brain settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, bool, Exception?> _logUpdateSpeedBrainSettings =
        LoggerMessage.Define<string?, bool>(LogLevel.Information, default, "Updating Speed Brain settings for zone {ZoneId} to {Enabled}");

    private static readonly Action<ILogger, string?, Exception?> _logUpdateSpeedBrainSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error updating Speed Brain settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableSpeedBrain =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Enabling Speed Brain for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableSpeedBrainFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error enabling Speed Brain for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableSpeedBrain =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Disabling Speed Brain for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableSpeedBrainFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error disabling Speed Brain for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGetFontSettings =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Getting font settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGetFontSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error getting font settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, bool, Exception?> _logUpdateFontSettings =
        LoggerMessage.Define<string?, bool>(LogLevel.Information, default, "Updating font settings for zone {ZoneId} to {Enabled}");

    private static readonly Action<ILogger, string?, Exception?> _logUpdateFontSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error updating font settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableFontOptimization =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Enabling font optimization for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableFontOptimizationFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error enabling font optimization for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableFontOptimization =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Disabling font optimization for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableFontOptimizationFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error disabling font optimization for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGetEarlyHintsSettings =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Getting Early Hints settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGetEarlyHintsSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error getting Early Hints settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, bool, Exception?> _logUpdateEarlyHintsSettings =
        LoggerMessage.Define<string?, bool>(LogLevel.Information, default, "Updating Early Hints settings for zone {ZoneId} to {Enabled}");

    private static readonly Action<ILogger, string?, Exception?> _logUpdateEarlyHintsSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error updating Early Hints settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableEarlyHints =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Enabling Early Hints for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnableEarlyHintsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error enabling Early Hints for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableEarlyHints =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Disabling Early Hints for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisableEarlyHintsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error disabling Early Hints for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGet0RttSettings =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Getting 0-RTT settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logGet0RttSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error getting 0-RTT settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, bool, Exception?> _logUpdate0RttSettings =
        LoggerMessage.Define<string?, bool>(LogLevel.Information, default, "Updating 0-RTT settings for zone {ZoneId} to {Enabled}");

    private static readonly Action<ILogger, string?, Exception?> _logUpdate0RttSettingsFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error updating 0-RTT settings for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnable0Rtt =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Enabling 0-RTT for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logEnable0RttFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error enabling 0-RTT for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisable0Rtt =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Disabling 0-RTT for zone {ZoneId}");

    private static readonly Action<ILogger, string?, Exception?> _logDisable0RttFailed =
        LoggerMessage.Define<string?>(LogLevel.Error, default, "Error disabling 0-RTT for zone {ZoneId}");

    private readonly ICloudflareClientUtil _client;
    private readonly ILogger<CloudflareSpeedUtil> _logger;

    public CloudflareSpeedUtil(ICloudflareClientUtil client, ILogger<CloudflareSpeedUtil> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async ValueTask<ZoneSettingsGetSpeedBrainSetting200Response?> GetSpeedBrainSettings(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logGetSpeedBrainSettings(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            return await BuildSpeedBrain(adapter, zoneId).GetAsync(cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logGetSpeedBrainSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsChangeSpeedBrainSetting200Response?> UpdateSpeedBrainSettings(string zoneId, bool enabled,
        CancellationToken cancellationToken = default)
    {
        _logUpdateSpeedBrainSettings(_logger, zoneId, enabled, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZoneSettingsChangeSpeedBrainSettingRequest
            {
                Value = enabled ? ZoneSettingsChangeSpeedBrainSettingRequestValue.On : ZoneSettingsChangeSpeedBrainSettingRequestValue.Off
            };
            return await BuildSpeedBrain(adapter, zoneId).PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logUpdateSpeedBrainSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsChangeSpeedBrainSetting200Response?> EnableSpeedBrain(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logEnableSpeedBrain(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZoneSettingsChangeSpeedBrainSettingRequest
            {
                Value = ZoneSettingsChangeSpeedBrainSettingRequestValue.On
            };
            return await BuildSpeedBrain(adapter, zoneId).PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logEnableSpeedBrainFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsChangeSpeedBrainSetting200Response?> DisableSpeedBrain(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logDisableSpeedBrain(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZoneSettingsChangeSpeedBrainSettingRequest
            {
                Value = ZoneSettingsChangeSpeedBrainSettingRequestValue.Off
            };
            return await BuildSpeedBrain(adapter, zoneId).PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logDisableSpeedBrainFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsGetFontsSetting200Response?> GetFontSettings(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logGetFontSettings(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            return await BuildFonts(adapter, zoneId).GetAsync(cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logGetFontSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsChangeFontsSetting200Response?> UpdateFontSettings(string zoneId, bool enabled,
        CancellationToken cancellationToken = default)
    {
        _logUpdateFontSettings(_logger, zoneId, enabled, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZoneSettingsChangeFontsSettingRequest
            {
                Value = enabled ? SpeedCloudflareFontsValue.On : SpeedCloudflareFontsValue.Off
            };

            return await BuildFonts(adapter, zoneId).PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logUpdateFontSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsChangeFontsSetting200Response?> EnableFontOptimization(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logEnableFontOptimization(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZoneSettingsChangeFontsSettingRequest
            {
                Value = SpeedCloudflareFontsValue.On
            };

            return await BuildFonts(adapter, zoneId).PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logEnableFontOptimizationFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsChangeFontsSetting200Response?> DisableFontOptimization(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logDisableFontOptimization(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZoneSettingsChangeFontsSettingRequest
            {
                Value = SpeedCloudflareFontsValue.Off
            };
            return await BuildFonts(adapter, zoneId).PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logDisableFontOptimizationFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsGetSingleSetting200Response?> GetEarlyHintsSettings(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logGetEarlyHintsSettings(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();

        try
        {
            return await BuildSetting(adapter, zoneId, "early_hints").GetAsync(cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logGetEarlyHintsSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsEditSingleSetting200Response?> UpdateEarlyHintsSettings(string zoneId, bool enabled,
        CancellationToken cancellationToken = default)
    {
        _logUpdateEarlyHintsSettings(_logger, zoneId, enabled, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1 { Enabled = enabled }
            };
            return await BuildSetting(adapter, zoneId, "early_hints").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logUpdateEarlyHintsSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsEditSingleSetting200Response?> EnableEarlyHints(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logEnableEarlyHints(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1 { Enabled = true }
            };
            return await BuildSetting(adapter, zoneId, "early_hints").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logEnableEarlyHintsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsEditSingleSetting200Response?> DisableEarlyHints(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logDisableEarlyHints(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1 { Enabled = false }
            };

            return await BuildSetting(adapter, zoneId, "early_hints").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logDisableEarlyHintsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsGetSingleSetting200Response?> Get0RttSettings(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logGet0RttSettings(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            return await BuildSetting(adapter, zoneId, "0rtt").GetAsync(cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logGet0RttSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsEditSingleSetting200Response?> Update0RttSettings(string zoneId, bool enabled,
        CancellationToken cancellationToken = default)
    {
        _logUpdate0RttSettings(_logger, zoneId, enabled, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1 { Enabled = enabled }
            };
            return await BuildSetting(adapter, zoneId, "0rtt").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logUpdate0RttSettingsFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsEditSingleSetting200Response?> Enable0Rtt(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logEnable0Rtt(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1 { Enabled = true }
            };
            return await BuildSetting(adapter, zoneId, "0rtt").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logEnable0RttFailed(_logger, zoneId, ex);
            throw;
        }
    }

    public async ValueTask<ZoneSettingsEditSingleSetting200Response?> Disable0Rtt(string zoneId,
        CancellationToken cancellationToken = default)
    {
        _logDisable0Rtt(_logger, zoneId, null);
        IRequestAdapter adapter = await _client.GetRequestAdapter(cancellationToken).NoSync();
        try
        {
            var requestBody = new ZonesZoneSettingsSingleRequest
            {
                ZonesZoneSettingsSingleRequestOneOf1 = new ZonesZoneSettingsSingleRequestOneOf1 { Enabled = false}
            };

            return await BuildSetting(adapter, zoneId, "0rtt").PatchAsync(requestBody, cancellationToken: cancellationToken).NoSync();
        }
        catch (Exception ex)
        {
            _logDisable0RttFailed(_logger, zoneId, ex);
            throw;
        }
    }

    internal static WithSettingItemRequestBuilder BuildSetting(IRequestAdapter adapter, string zoneId, string settingId)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new WithSettingItemRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["zoneId"] = zoneId, ["settingId"] = settingId }, adapter);
    }

    internal static Speed_brainRequestBuilder BuildSpeedBrain(IRequestAdapter adapter, string zoneId)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new Speed_brainRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["zoneId"] = zoneId }, adapter);
    }

    internal static FontsRequestBuilder BuildFonts(IRequestAdapter adapter, string zoneId)
    {
        string baseUrl = adapter.BaseUrl ?? throw new InvalidOperationException("The Cloudflare request adapter has no base URL.");
        return new FontsRequestBuilder(new Dictionary<string, object> { ["baseurl"] = baseUrl, ["zoneId"] = zoneId }, adapter);
    }
}
