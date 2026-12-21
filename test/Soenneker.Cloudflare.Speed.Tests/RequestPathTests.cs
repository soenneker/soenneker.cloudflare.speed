using System;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Cloudflare.Speed.Tests;

public sealed class RequestPathTests
{
    [Test]
    public void Builders_preserve_the_configured_base_url_and_path_parameters()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider()) { BaseUrl = "https://example.invalid/custom" };

        Uri setting = CloudflareSpeedUtil.BuildSetting(adapter, "abc-123", "early_hints").ToGetRequestInformation().URI;
        if (setting.AbsoluteUri != "https://example.invalid/custom/zones/abc-123/settings/early_hints")
            throw new InvalidOperationException($"Unexpected request URI {setting}");

        Uri speedBrain = CloudflareSpeedUtil.BuildSpeedBrain(adapter, "abc-123").ToGetRequestInformation().URI;
        if (speedBrain.AbsoluteUri != "https://example.invalid/custom/zones/abc-123/settings/speed_brain")
            throw new InvalidOperationException($"Unexpected request URI {speedBrain}");

        Uri fonts = CloudflareSpeedUtil.BuildFonts(adapter, "abc-123").ToGetRequestInformation().URI;
        if (fonts.AbsoluteUri != "https://example.invalid/custom/zones/abc-123/settings/fonts")
            throw new InvalidOperationException($"Unexpected request URI {fonts}");
    }
}
