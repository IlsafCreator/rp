namespace ModelLib;

public enum PhoneCallStatus
{
    Failed,
    Missed,
    Declined,
    Accepted,
}

public class PhoneCall
{
    private PhoneCall(
        PhoneCallStatus status,
        DateTime start,
        DateTime end,
        TimeSpan dialUpDuration,
        TimeSpan talkDuration,
        PhoneNumber caller,
        PhoneNumber callee)
    {
        ValidateInvariants(caller, callee, start, end, dialUpDuration, talkDuration, status);

        Status = status;
        Start = start;
        End = end;
        DialUpDuration = dialUpDuration;
        TalkDuration = talkDuration;
        TotalDuration = end - start;
        Caller = caller;
        Callee = callee;
    }

    public PhoneCallStatus Status { get; }

    public DateTime Start { get; }

    public TimeSpan DialUpDuration { get; }

    public TimeSpan TalkDuration { get; }

    public TimeSpan TotalDuration { get; }

    public DateTime End { get; }

    public PhoneNumber Caller { get; }

    public PhoneNumber Callee { get; }

    private static void ValidateInvariants(
        PhoneNumber caller,
        PhoneNumber callee,
        DateTime start,
        DateTime end,
        TimeSpan dialUpDuration,
        TimeSpan talkDuration,
        PhoneCallStatus status)
    {
        // Абонент не может звонить самому себе
        if (caller.Equals(callee))
        {
            throw new ArgumentException("Caller and callee cannot be the same");
        }

        // Время окончания не может быть меньше времени начала
        if (end < start)
        {
            throw new ArgumentException("End time cannot be less than start time");
        }

        // Все длительности неотрицательные
        if (dialUpDuration < TimeSpan.Zero)
        {
            throw new ArgumentException("Dial-up duration cannot be negative");
        }

        if (talkDuration < TimeSpan.Zero)
        {
            throw new ArgumentException("Talk duration cannot be negative");
        }

        // Проверка равенств
        TimeSpan totalDuration = end - start;
        if (totalDuration != dialUpDuration + talkDuration)
        {
            throw new ArgumentException("Total duration must equal dial-up duration plus talk duration");
        }

        // Статус-специфичные ограничения
        switch (status)
        {
            case PhoneCallStatus.Failed:
                if (dialUpDuration != TimeSpan.Zero || talkDuration != TimeSpan.Zero)
                {
                    throw new ArgumentException("Failed call must have zero durations");
                }

                break;

            case PhoneCallStatus.Missed:
            case PhoneCallStatus.Declined:
                if (talkDuration != TimeSpan.Zero)
                {
                    throw new ArgumentException($"{status} call must have zero talk duration");
                }

                break;

            case PhoneCallStatus.Accepted:
                if (talkDuration == TimeSpan.Zero)
                {
                    throw new ArgumentException("Accepted call must have non-zero talk duration");
                }

                break;
        }
    }

#pragma warning disable SA1202
    public static PhoneCall CreateFailed(DateTime start, PhoneNumber caller, PhoneNumber callee)
#pragma warning restore SA1202
    {
        return new PhoneCall(
            status: PhoneCallStatus.Failed,
            start: start,
            end: start,
            dialUpDuration: TimeSpan.Zero,
            talkDuration: TimeSpan.Zero,
            caller: caller,
            callee: callee);
    }

    public static PhoneCall CreateMissed(DateTime start, DateTime end, PhoneNumber caller, PhoneNumber callee)
    {
        TimeSpan totalDuration = end - start;
        return new PhoneCall(
            status: PhoneCallStatus.Missed,
            start: start,
            end: end,
            dialUpDuration: totalDuration,
            talkDuration: TimeSpan.Zero,
            caller: caller,
            callee: callee);
    }

    public static PhoneCall CreateDeclined(DateTime start, DateTime end, PhoneNumber caller, PhoneNumber callee)
    {
        TimeSpan totalDuration = end - start;
        return new PhoneCall(
            status: PhoneCallStatus.Declined,
            start: start,
            end: end,
            dialUpDuration: totalDuration,
            talkDuration: TimeSpan.Zero,
            caller: caller,
            callee: callee);
    }

    public static PhoneCall CreateAccepted(
        DateTime start,
        DateTime acceptedAt,
        DateTime end,
        PhoneNumber caller,
        PhoneNumber callee)
    {
        TimeSpan dialUpDuration = acceptedAt - start;
        TimeSpan talkDuration = end - acceptedAt;

        return new PhoneCall(
            status: PhoneCallStatus.Accepted,
            start: start,
            end: end,
            dialUpDuration: dialUpDuration,
            talkDuration: talkDuration,
            caller: caller,
            callee: callee);
    }

    public override string ToString()
    {
        return $"{Status} call from {Caller} to {Callee} at {Start}";
    }
}