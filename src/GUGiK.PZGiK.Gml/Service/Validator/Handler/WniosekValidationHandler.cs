using System;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekValidationHandler
    : IValidationHandler<WniosekValidation, WniosekValid>
{
    private readonly IMessageBus _bus;

    public WniosekValidationHandler()
        : this(new MessageBus())
    {
    }
    public WniosekValidationHandler(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    public async Task<WniosekValid> Handle(WniosekValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WniosekValid v = validation.Valid;

        if (v.WewnetrznyId.Value?.HasValue() == true)
        {
            v.WewnetrznyId.SetPass();
        }

        var wniosekP = v.WniosekP.Value;
        var wniosekEGiB = v.WniosekEGiB.Value;

        if (wniosekP is null && wniosekEGiB is null)
        {
            v.WniosekP.SetFail("Brak wniosku P.", CodeValidation.MissingData);
            v.WniosekEGiB.SetFail("Brak wniosku EGiB.", CodeValidation.MissingData);
        }
        else
        {
            if (wniosekP is not null)
            {
                await _bus.SendAsync(new WniosekPValidation(wniosekP))
                       .ConfigureAwait(false);

                v.WniosekP.SetStatus();
            }

            if (wniosekEGiB is not null)
            {
                await _bus.SendAsync(new WniosekEGiBValidation(wniosekEGiB))
                    .ConfigureAwait(false);

                v.WniosekEGiB.SetStatus();
            }
        }

        v.SetStatus();

        return v;
    }
}
