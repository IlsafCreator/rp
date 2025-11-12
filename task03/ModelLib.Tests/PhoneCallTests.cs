using ModelLib;

namespace ModelLib.Tests;

public class PhoneCallTests
{
    private readonly PhoneNumber _caller = new PhoneNumber("+71234567890");
    private readonly PhoneNumber _callee = new PhoneNumber("+79876543210");

    [Fact]
    public void Can_create_failed_call()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);

        PhoneCall call = PhoneCall.CreateFailed(start, _caller, _callee);

        Assert.Equal(PhoneCallStatus.Failed, call.Status);
        Assert.Equal(start, call.Start);
        Assert.Equal(start, call.End);
        Assert.Equal(TimeSpan.Zero, call.DialUpDuration);
        Assert.Equal(TimeSpan.Zero, call.TalkDuration);
        Assert.Equal(TimeSpan.Zero, call.TotalDuration);
    }

    [Fact]
    public void Can_create_missed_call()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime end = new DateTime(2024, 1, 1, 10, 0, 30);

        PhoneCall call = PhoneCall.CreateMissed(start, end, _caller, _callee);

        Assert.Equal(PhoneCallStatus.Missed, call.Status);
        Assert.Equal(start, call.Start);
        Assert.Equal(end, call.End);
        Assert.Equal(TimeSpan.FromSeconds(30), call.DialUpDuration);
        Assert.Equal(TimeSpan.Zero, call.TalkDuration);
        Assert.Equal(TimeSpan.FromSeconds(30), call.TotalDuration);
    }

    [Fact]
    public void Can_create_declined_call()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime end = new DateTime(2024, 1, 1, 10, 0, 15);

        PhoneCall call = PhoneCall.CreateDeclined(start, end, _caller, _callee);

        Assert.Equal(PhoneCallStatus.Declined, call.Status);
        Assert.Equal(start, call.Start);
        Assert.Equal(end, call.End);
        Assert.Equal(TimeSpan.FromSeconds(15), call.DialUpDuration);
        Assert.Equal(TimeSpan.Zero, call.TalkDuration);
        Assert.Equal(TimeSpan.FromSeconds(15), call.TotalDuration);
    }

    [Fact]
    public void Can_create_accepted_call()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime acceptedAt = new DateTime(2024, 1, 1, 10, 0, 10);
        DateTime end = new DateTime(2024, 1, 1, 10, 5, 0);

        PhoneCall call = PhoneCall.CreateAccepted(start, acceptedAt, end, _caller, _callee);

        Assert.Equal(PhoneCallStatus.Accepted, call.Status);
        Assert.Equal(start, call.Start);
        Assert.Equal(end, call.End);
        Assert.Equal(TimeSpan.FromSeconds(10), call.DialUpDuration);
        Assert.Equal(TimeSpan.FromMinutes(4) + TimeSpan.FromSeconds(50), call.TalkDuration);
        Assert.Equal(TimeSpan.FromMinutes(5), call.TotalDuration);
    }

    [Fact]
    public void Cannot_create_call_with_same_caller_and_callee()
    {
        PhoneNumber sameNumber = new PhoneNumber("+71234567890");
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);

        Assert.Throws<ArgumentException>(() =>
            PhoneCall.CreateFailed(start, sameNumber, sameNumber));
    }

    [Fact]
    public void Cannot_create_call_with_end_before_start()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime end = new DateTime(2024, 1, 1, 9, 0, 0);

        Assert.Throws<ArgumentException>(() =>
            PhoneCall.CreateMissed(start, end, _caller, _callee));
    }

    [Fact]
    public void Total_duration_equals_dial_up_plus_talk_duration()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime acceptedAt = new DateTime(2024, 1, 1, 10, 0, 15);
        DateTime end = new DateTime(2024, 1, 1, 10, 2, 30);

        PhoneCall call = PhoneCall.CreateAccepted(start, acceptedAt, end, _caller, _callee);

        Assert.Equal(call.DialUpDuration + call.TalkDuration, call.TotalDuration);
        Assert.Equal(end - start, call.TotalDuration);
    }

    [Fact]
    public void Cannot_create_accepted_call_with_zero_talk_duration()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime acceptedAt = new DateTime(2024, 1, 1, 10, 0, 0); // Принят сразу
        DateTime end = new DateTime(2024, 1, 1, 10, 0, 0); // Закончен сразу

        Assert.Throws<ArgumentException>(() =>
            PhoneCall.CreateAccepted(start, acceptedAt, end, _caller, _callee));
    }

    [Fact]
    public void Cannot_create_call_with_negative_durations()
    {
        DateTime start = new DateTime(2024, 1, 1, 10, 0, 0);
        DateTime acceptedAt = new DateTime(2024, 1, 1, 9, 0, 0); // acceptedAt до start
        DateTime end = new DateTime(2024, 1, 1, 10, 5, 0);

        Assert.Throws<ArgumentException>(() =>
            PhoneCall.CreateAccepted(start, acceptedAt, end, _caller, _callee));
    }
}