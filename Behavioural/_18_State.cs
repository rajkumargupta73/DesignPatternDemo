// =====================================================================
// STATE  (Behavioural)
//
// Intent:   Allow an object to change its behaviour when its internal
//           STATE changes. It appears to change its class.
// Analogy:  Traffic light. RED, GREEN, YELLOW each behave differently
//           AND determine the next state.
// =====================================================================

namespace DesignPatterns.Behavioural.State;

// 1. State interface
public interface IPlayerState
{
    void Play(MediaPlayer ctx);
    void Pause(MediaPlayer ctx);
    void Stop(MediaPlayer ctx);
}

// 2. Concrete states
public class PlayingState : IPlayerState
{
    public void Play(MediaPlayer c)  => Console.WriteLine("  (already playing)");
    public void Pause(MediaPlayer c) { Console.WriteLine("  >> pause"); c.State = new PausedState(); }
    public void Stop(MediaPlayer c)  { Console.WriteLine("  >> stop");  c.State = new StoppedState(); }
}
public class PausedState : IPlayerState
{
    public void Play(MediaPlayer c)  { Console.WriteLine("  >> resume"); c.State = new PlayingState(); }
    public void Pause(MediaPlayer c) => Console.WriteLine("  (already paused)");
    public void Stop(MediaPlayer c)  { Console.WriteLine("  >> stop");   c.State = new StoppedState(); }
}
public class StoppedState : IPlayerState
{
    public void Play(MediaPlayer c)  { Console.WriteLine("  >> start"); c.State = new PlayingState(); }
    public void Pause(MediaPlayer c) => Console.WriteLine("  (stopped - can't pause)");
    public void Stop(MediaPlayer c)  => Console.WriteLine("  (already stopped)");
}

// 3. Context - delegates calls to the current state
public class MediaPlayer
{
    public IPlayerState State { get; set; } = new StoppedState();
    public void Play()  => State.Play(this);
    public void Pause() => State.Pause(this);
    public void Stop()  => State.Stop(this);
    public string CurrentStateName => State.GetType().Name.Replace("State", "");
}

public static class StateDemo
{
    public static void Run()
    {
        var p = new MediaPlayer();
        ShowState(p);

        p.Play();  ShowState(p);
        p.Pause(); ShowState(p);
        p.Play();  ShowState(p);
        p.Stop();  ShowState(p);
        p.Pause(); ShowState(p);   // shouldn't pause from Stopped

        Console.WriteLine();
        Console.WriteLine("Each State is a CLASS. Transitions are explicit.");
        Console.WriteLine("No giant `switch (state)` repeated across every method.");
    }

    static void ShowState(MediaPlayer p) =>
        Console.WriteLine($"  state = {p.CurrentStateName}");
}
