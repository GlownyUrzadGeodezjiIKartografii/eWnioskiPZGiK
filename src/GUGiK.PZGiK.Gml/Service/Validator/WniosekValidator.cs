namespace GUGiK.PZGiK.Gml;

public sealed class WniosekValidator
{
    private readonly IMessageBus _bus;

    public WniosekValidator()
    {
        _bus = new MessageBus();
    }

    public WniosekValidator(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    public Task<WniosekValid> ValidateAsync(Wniosek model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekValid> ValidateAsync(WniosekValid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekValidation(valid));
    }

    public Task<WniosekEGiBValid> ValidateAsync(WniosekEGiB model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekEGiBValid> ValidateAsync(WniosekEGiBValid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekEGiBValidation(valid));
    }

    public Task<WniosekPValid> ValidateAsync(WniosekP model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekPValid> ValidateAsync(WniosekPValid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekPValidation(valid));
    }

    public Task<WniosekP1Valid> ValidateAsync(WniosekP1 model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekP1Valid> ValidateAsync(WniosekP1Valid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekP1Validation(valid));
    }

    public Task<WniosekP2Valid> ValidateAsync(WniosekP2 model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekP2Valid> ValidateAsync(WniosekP2Valid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekP2Validation(valid));
    }

    public Task<WniosekP3Valid> ValidateAsync(WniosekP3 model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekP3Valid> ValidateAsync(WniosekP3Valid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekP3Validation(valid));
    }

    public Task<WniosekP4Valid> ValidateAsync(WniosekP4 model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekP4Valid> ValidateAsync(WniosekP4Valid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekP4Validation(valid));
    }

    public Task<WniosekP5Valid> ValidateAsync(WniosekP5 model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekP5Valid> ValidateAsync(WniosekP5Valid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekP5Validation(valid));
    }

    public Task<WniosekP6Valid> ValidateAsync(WniosekP6 model)
    {
        if (model is null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        return ValidateAsync(model.ToValid());
    }
    public Task<WniosekP6Valid> ValidateAsync(WniosekP6Valid valid)
    {
        if (valid is null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        return _bus.SendAsync(new WniosekP6Validation(valid));
    }
}
