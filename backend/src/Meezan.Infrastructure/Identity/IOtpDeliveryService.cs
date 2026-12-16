using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;

namespace Meezan.Infrastructure.Identity;

public interface IOtpDeliveryService
{
    Task<OtpDeliveryResult> SendOtpAsync(string channel, string destination, string code, string purposeLabelAr, CancellationToken ct);
}
