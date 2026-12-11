#nullable disable
using System;
using System.Collections.Generic;

public readonly struct SensoryInput
{
    public string Ear { get; }
    public string Skin { get; }
    public string Eye { get; }

    public SensoryInput(string ear, string skin, string eye)
    {
        Ear = ear;
        Skin = skin;
        Eye = eye;
    }
}

public class Automata : Skill
{
    // construct automata in subclass constructor by adding automatons.
    public Dictionary<int, Action> Automatas { get; } = new();
    public int Mode { get; set; } = 0;
    public SensoryInput InputData { get; private set; } = new SensoryInput("", "", "");
    public TimeGate Tg { get; set; } = new TimeGate(5);

    public void AddAutomaton(Action automaton)
    {
        Automatas[Automatas.Count] = automaton;
    }

    public sealed override void Input(string ear, string skin, string eye)
    {
        InputData = new SensoryInput(ear, skin, eye);
        if (Automatas.TryGetValue(Mode, out var automaton))
            automaton();
    }
}


// ──≼ AUTOMATONS ≽──


public static class AutomatonTests
{
    public static void TestTrg(Automata skill)
    {
        if (skill.InputData.Ear == "test1")
            skill.SetSimpleAlg("automata tested");
    }
}

public class Automaton
{
    protected readonly Automata _automata;

    public Automaton(Automata skill)
    {
        _automata = skill;
    }

    public virtual void Action() { }
}

public class AtmtStrTrg : Automaton
{
    // str trig automatons
    private readonly string _trg;

    public AtmtStrTrg(string trg, Automata skill) : base(skill)
    {
        _trg = trg;
    }

    public override void Action()
    {
        if (_automata.InputData.Ear == _trg)
        {
            _automata.Mode = 1;
            _automata.SetSimpleAlg("ahem ahem");
            _automata.Tg.OpenGate();
        }
    }
}

public class AtmtSetTrg : Automaton
{
    // hashset trig automaton
    private readonly HashSet<string> _trg;
    private readonly Responder _declaration;

    public AtmtSetTrg(Automata skill, HashSet<string> trg, Responder declaration) : base(skill)
    {
        _trg = trg;
        _declaration = declaration;
    }

    public override void Action()
    {
        if (_trg.Contains(_automata.InputData.Ear))
        {
            _automata.Mode = 1;
            _automata.SetSimpleAlg(_declaration.GetAResponse());
            _automata.Tg.OpenGate();
        }
    }
}

public class AtmtDeclare : Automaton
{
    // declares start of process and moves forward after "ok"
    public PercentDripper Dripper { get; } = new PercentDripper();
    public string ModePlusStatement { get; set; } = "moving on";
    public string CancelStatement { get; set; } = "cancelling automata";
    private readonly Responder _r1;

    public AtmtDeclare(Automata skill, Responder responder) : base(skill)
    {
        _r1 = responder;
    }

    public override void Action()
    {
        // next mode
        if (_automata.InputData.Ear == "ok")
        {
            _automata.Mode += 1;
            _automata.SetSimpleAlg(ModePlusStatement);
            _automata.Tg.OpenGate();
            return;
        }
        // time out:
        if (_automata.Tg.IsClosed())
        {
            _automata.Mode = 0;
            _automata.SetSimpleAlg(CancelStatement);
            return;
        }
        // stand by
        if (Dripper.Drip())
            _automata.SetSimpleAlg(_r1.GetAResponse());
    }
}

public class AtmtProcessV1 : Automaton
{
    // stays on process till time out or "enough"
    private readonly Responder _r2;
    private readonly TrgEveryNMinutes _trg = new TrgEveryNMinutes(1);
    private int _counter = 0;
    private readonly Responder _finished;
    private readonly Responder _canceled;

    public AtmtProcessV1(Automata skill, Responder whilst, Responder finished, Responder canceled) : base(skill)
    {
        _r2 = whilst;
        _finished = finished;
        _canceled = canceled;
    }

    public override void Action()
    {
        if (_automata.InputData.Ear == "enough")
        {
            _automata.Mode = 0;
            _automata.SetSimpleAlg(_canceled.GetAResponse());
            return;
        }
        if (_automata.Tg.IsClosed())
        {
            _automata.Mode = 0;
            _automata.SetSimpleAlg(_finished.GetAResponse());
            return;
        }
        if (_trg.Trigger())
        {
            _automata.SetSimpleAlg($"{_counter} minutes have past {_r2.GetAResponse()}");
            _counter += 1;
            return;
        }
        if (!string.IsNullOrEmpty(_automata.InputData.Ear))
        {
            _automata.SetSimpleAlg(_r2.GetAResponse());
            return;
        }
    }
}